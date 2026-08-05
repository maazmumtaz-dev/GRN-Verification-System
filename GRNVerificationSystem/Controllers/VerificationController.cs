using System;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;
using System.Collections.Generic;

namespace GRNVerificationSystem.Controllers
{
    public class VerificationController : Controller
    {
        private GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        private int GetCurrentUserId()
        {
            if (Session["UserId"] != null)
                return Convert.ToInt32(Session["UserId"]);
            return 1; // fallback
        }

        // ========== INDEX – Show Verified Gate Entries =========
        public ActionResult Index()
        {
            var pendingGates = db.gate_entry_master
                .Where(g => g.Status == "Verified")
                .OrderByDescending(g => g.EntryDate)
                .Select(g => new PendingGateEntryMV
                {
                    // IMPORTANT: Pass GRN ID
                    GrnId = db.grn_master
                        .Where(x => x.GateEntryId == g.Id)
                        .Select(x => x.GrnId)
                        .FirstOrDefault(),

                    GateEntryId = g.Id,

                    // Show actual GRN Number
                    GrnNo = db.grn_master
                        .Where(x => x.GateEntryId == g.Id)
                        .Select(x => x.GrnNo)
                        .FirstOrDefault() ?? "N/A",

                    BillNo = g.BillNumber ?? "N/A",

                    CustomerName = g.CustomerId.HasValue
                        ? db.customer_master
                            .Where(c => c.CustomerId == g.CustomerId)
                            .Select(c => c.CustomerName)
                            .FirstOrDefault() ?? "N/A"
                        : "N/A",

                    SupplierName = g.SupplierId.HasValue
                        ? db.supplier_master
                            .Where(s => s.SupplierId == g.SupplierId)
                            .Select(s => s.SupplierName)
                            .FirstOrDefault() ?? "N/A"
                        : "N/A",

                    GateNo = g.GatePassNo ?? "N/A",

                    TotalPackages = db.gate_entry_package
                        .Count(p => p.GateEntryId == g.Id),

                    TotalLength = g.TotalQuantity,

                    EntryDate = g.EntryDate ?? DateTime.Now,

                    Status = g.Status ?? "Pending Verification",

                    // ================= NEW =================

                    HasDemand = db.ProductionDemandHeaders.Any(d =>
                        d.GrnId == db.grn_master
                            .Where(x => x.GateEntryId == g.Id)
                            .Select(x => x.GrnId)
                            .FirstOrDefault()),

                    DemandId = db.ProductionDemandHeaders
                        .Where(d => d.GrnId == db.grn_master
                            .Where(x => x.GateEntryId == g.Id)
                            .Select(x => x.GrnId)
                            .FirstOrDefault())
                        .Select(d => (int?)d.DemandId)
                        .FirstOrDefault()

                    // =======================================
                })
                .ToList();

            return View(pendingGates);
        }
        // ========== CREATE (GET) - Gate Entry Verification Page ==========
        [HttpGet]
        public ActionResult Create(int? gateEntryId)
        {
            return Verify(gateEntryId);
        }

        // ========== VERIFY (GET) – Renamed from Create ==========
        [HttpGet]
        public ActionResult Verify(int? gateEntryId)
        {
            if (gateEntryId == null)
            {
                TempData["Error"] = "❌ Gate Entry ID is missing!";
                return RedirectToAction("Index");
            }

            var gate = db.gate_entry_master.Find(gateEntryId.Value);
            if (gate == null)
            {
                TempData["Error"] = $"❌ Gate Entry #{gateEntryId} not found.";
                return RedirectToAction("Index");
            }

            // Prevent duplicate verification
            var alreadyVerified = db.verification_master.Any(v => v.GrnId == gate.Id);
            if (alreadyVerified)
            {
                TempData["Error"] = "❌ This Gate Entry has already been verified.";
                return RedirectToAction("Index");
            }

            var model = new VerificationMV
            {
                GrnId = gate.Id,
                GrnNo = gate.GateEntryNo ?? "N/A",
                BillNo = gate.BillNumber ?? "N/A",
                GateNo = gate.GatePassNo ?? "N/A",
                TotalMeters = gate.TotalQuantity,
                CustomerName = gate.CustomerId.HasValue ?
                    db.customer_master.Where(c => c.CustomerId == gate.CustomerId).Select(c => c.CustomerName).FirstOrDefault() ?? "N/A"
                    : "N/A",
                SupplierName = gate.SupplierId.HasValue ?
                    db.supplier_master.Where(s => s.SupplierId == gate.SupplierId).Select(s => s.SupplierName).FirstOrDefault() ?? "N/A"
                    : "N/A",
                DriverName = gate.DriverName ?? "N/A",
                VehicleNo = gate.VehicleNo ?? "N/A",
                VerificationMode = "Final",   // always Final
                Status = "Pending Verification"
            };

            // Load packages and items (same as before, but with improved error handling)
            var packages = db.gate_entry_package
                .Where(p => p.GateEntryId == gate.Id)
                .ToList();

            if (packages.Any())
            {
                model.Packages = packages.Select(p => new VerificationPackageMV
                {
                    PackageId = p.Id,
                    PackageName = p.PackageName ?? $"Package-{p.Id}",
                    ExpectedItems = p.TotalItems ?? 0,
                    ExpectedMeters = p.TotalMeters ?? 0m,
                    PackageStatus = "Pending",
                    Items = db.gate_entry_items
                        .Where(i => i.PackageId == p.Id)
                        .Select(i => new VerificationItemMV
                        {
                            FabricId = i.FabricId,
                            ColorId = i.ColorId,
                            ExpectedQuantity = i.Quantity,
                            ExpectedLength = i.Length ?? 0m,
                            ExpectedMeters = i.TotalMeters ?? 0m,
                            FabricName = db.fabric_master.Where(f => f.FabricId == i.FabricId).Select(f => f.FabricName).FirstOrDefault() ?? "",
                            ColorName = db.color_master.Where(c => c.ColorId == i.ColorId).Select(c => c.ColorName).FirstOrDefault() ?? "",
                            UnitName = db.unit_master.Where(u => u.UnitId == i.UnitId).Select(u => u.UnitName).FirstOrDefault() ?? ""
                        }).ToList()
                }).ToList();
            }
            else
            {
                model.Packages = new List<VerificationPackageMV>();
            }

            LoadDropdowns(model);

            return View(model);
        }

        // ========== VERIFY (POST) ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Verify(VerificationMV model)
        {
            try
            {
                var gate = db.gate_entry_master.Find(model.GrnId);
                if (gate == null)
                {
                    ModelState.AddModelError("", "Gate Entry not found!");
                    LoadDropdowns(model);
                    return View(model);
                }

                // Prevent duplicate
                if (db.verification_master.Any(v => v.GrnId == gate.Id))
                {
                    ModelState.AddModelError("", "This Gate Entry is already verified.");
                    LoadDropdowns(model);
                    return View(model);
                }

                // ---- Create or update GRN Master ----
                var grn = db.grn_master.FirstOrDefault(g => g.GrnNo == gate.GateEntryNo);
                if (grn == null)
                {
                    grn = new grn_master
                    {
                        GrnNo = gate.GateEntryNo,
                        GateEntryId = gate.Id,
                        BillNo = gate.BillNumber,
                        GateNo = gate.GatePassNo,
                        CustomerId = gate.CustomerId ?? 0,
                        SupplierId = gate.SupplierId,
                        DriverName = gate.DriverName,
                        DriverPhone = gate.DriverPhone,
                        VehicleNo = gate.VehicleNo,
                        TotalMeters = gate.TotalQuantity,
                        EntryDate = gate.EntryDate ?? DateTime.Now,
                        Status = "Pending Verification",
                        CreatedBy = GetCurrentUserId(),
                        CreatedAt = DateTime.Now
                    };
                    db.grn_master.Add(grn);
                    db.SaveChanges();
                }
                else
                {
                    grn.GateEntryId = gate.Id;
                    grn.BillNo = gate.BillNumber;
                    grn.GateNo = gate.GatePassNo;
                    grn.CustomerId = gate.CustomerId ?? 0;
                    grn.SupplierId = gate.SupplierId;
                    grn.DriverName = gate.DriverName;
                    grn.DriverPhone = gate.DriverPhone;
                    grn.VehicleNo = gate.VehicleNo;
                    grn.TotalMeters = gate.TotalQuantity;

                    db.SaveChanges();
                }

                // ---- Create Verification Record ----
                verification_master verification = new verification_master
                {
                    GrnId = grn.GrnId,
                    VerificationMode = "Final",
                    VerifiedBy = GetCurrentUserId(),
                    VerifiedDate = DateTime.Now,
                    Status = model.Status   // "Verified" or "Rejected"
                };
                db.verification_master.Add(verification);
                db.SaveChanges();

                // ---- Update Gate Entry Status ----
                gate.Status = model.Status;   // "Verified" or "Rejected"
                db.SaveChanges();

                // ---- Also update GRN status ----
                grn.Status = model.Status;
                db.SaveChanges();

                TempData["Success"] = $"✅ Verification {model.Status} successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                LoadDropdowns(model);
                return View(model);
            }
        }

        // ========== DETAILS – Complete read-only information ==========
        [HttpGet]
        public ActionResult Details(int id)
        {
            var gate = db.gate_entry_master.Find(id);

            if (gate == null)
                return HttpNotFound();

            var grn = db.grn_master.FirstOrDefault(g => g.GrnNo == gate.GateEntryNo);

            if (grn == null)
                return HttpNotFound();

            var verification = db.verification_master
                .FirstOrDefault(v => v.GrnId == grn.GrnId);

            if (verification == null)
                return HttpNotFound();
     


            var model = new VerificationDetailMV
            {
                VerificationId = verification.VerificationId,
                GrnId = grn.GrnId,
                GrnNo = grn.GrnNo ?? "N/A",
                BillNo = gate.BillNumber ?? "N/A",
                GateNo = gate.GatePassNo ?? "N/A",
                CustomerName = gate.CustomerId.HasValue ?
                    db.customer_master.Where(c => c.CustomerId == gate.CustomerId).Select(c => c.CustomerName).FirstOrDefault() ?? "N/A"
                    : "N/A",
                SupplierName = gate.SupplierId.HasValue ?
                    db.supplier_master.Where(s => s.SupplierId == gate.SupplierId).Select(s => s.SupplierName).FirstOrDefault() ?? "N/A"
                    : "N/A",
                DriverName = gate.DriverName ?? "N/A",
                VehicleNo = gate.VehicleNo ?? "N/A",
                TotalPackages = db.gate_entry_package.Count(p => p.GateEntryId == gate.Id),
                TotalLength = gate.TotalQuantity,
                EntryDate = gate.EntryDate ?? DateTime.Now,
                VerifiedDate = verification.VerifiedDate ?? DateTime.Now,
                VerifiedBy = verification.VerifiedBy ?? 0,
                VerificationMode = verification.VerificationMode ?? "Final",
                Status = verification.Status ?? "Pending Verification",
                Remarks = ""
            };

            // Load packages and items for display
            var packages = db.gate_entry_package
                .Where(p => p.GateEntryId == gate.Id)
                .ToList();

            model.Packages = packages.Select(p => new VerificationPackageMV
            {
                PackageId = p.Id,
                PackageName = p.PackageName ?? $"Package-{p.Id}",
                ExpectedItems = p.TotalItems ?? 0,
                ExpectedMeters = p.TotalMeters ?? 0m,
                PackageStatus = "Verified", // not relevant for details
                Items = db.gate_entry_items
                    .Where(i => i.PackageId == p.Id)
                    .Select(i => new VerificationItemMV
                    {
                        FabricId = i.FabricId,
                        ColorId = i.ColorId,
                        ExpectedQuantity = i.Quantity,
                        ExpectedLength = i.Length ?? 0m,
                        ExpectedMeters = i.TotalMeters ?? 0m,
                        FabricName = db.fabric_master.Where(f => f.FabricId == i.FabricId).Select(f => f.FabricName).FirstOrDefault() ?? "",
                        ColorName = db.color_master.Where(c => c.ColorId == i.ColorId).Select(c => c.ColorName).FirstOrDefault() ?? "",
                        UnitName = db.unit_master.Where(u => u.UnitId == i.UnitId).Select(u => u.UnitName).FirstOrDefault() ?? ""
                    }).ToList()
            }).ToList();

            return View(model);
        }

        // ========== REMOVED Edit and Delete ==========

        private void LoadDropdowns(VerificationMV model)
        {
            // Only two statuses now
            ViewBag.StatusList = new SelectList(new[] { "Pending Verification", "Verified", "Rejected" });
            // VerificationMode is always "Final", no dropdown needed
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}