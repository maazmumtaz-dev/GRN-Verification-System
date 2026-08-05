using DatabaseLayer;
using GRNVerificationSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class ProductionDemandController : Controller
    {
        private GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        private int GetCurrentUserId()
        {
            if (Session["UserId"] != null)
                return Convert.ToInt32(Session["UserId"]);
            return 1; // fallback  
        }

        public ActionResult Index()
        {
            var list = (from demand in db.ProductionDemandHeaders
                        join grn in db.grn_master
                            on demand.GrnId equals grn.GrnId
                        join verify in db.verification_master
                            on grn.GrnId equals verify.GrnId
                        where verify.Status == "Verified"
                        select new ProductionDemandListVM
                        {
                            GateEntryId = grn.GateEntryId ?? 0,
                            GrnId = grn.GrnId,
                            GrnNo = grn.GrnNo ?? "N/A",
                            BillNo = grn.BillNo ?? "N/A",

                            CustomerName = db.customer_master
                                .Where(c => c.CustomerId == grn.CustomerId)
                                .Select(c => c.CustomerName)
                                .FirstOrDefault() ?? "N/A",

                            SupplierName = db.supplier_master
                                .Where(s => s.SupplierId == grn.SupplierId)
                                .Select(s => s.SupplierName)
                                .FirstOrDefault() ?? "N/A",

                            GateNo = grn.GateNo ?? "N/A",

                            TotalPackages = db.gate_entry_package
                                .Count(p => p.GateEntryId == grn.GateEntryId),

                            TotalLength = grn.TotalMeters ?? 0m,

                            VerificationDate = verify.VerifiedDate ?? DateTime.Now,
                            VerifiedBy = verify.VerifiedBy ?? 0,

                            HasDemand = true,
                            DemandId = demand.DemandId,
                            DemandStatus = demand.Status,

                            // Purchase Order
                            HasPurchaseOrder = db.PurchaseOrderHeaders
                                .Any(po => po.DemandId == demand.DemandId),

                            PurchaseOrderId = db.PurchaseOrderHeaders
                                .Where(po => po.DemandId == demand.DemandId)
                                .Select(po => (int?)po.PurchaseOrderId)
                                .FirstOrDefault()
                        })
                        .GroupBy(x => x.DemandId)
                        .Select(g => g.FirstOrDefault())
                        .OrderByDescending(x => x.VerificationDate)
                        .ToList();

            return View(list);
        }

        // ============================ CREATE (GET) ============================
        [HttpGet]
        public ActionResult Create(int? grnId)
        {
            if (!grnId.HasValue)
            {
                TempData["Error"] = "❌ GRN ID is missing.";
                return RedirectToAction("Index");
            }

            System.Diagnostics.Debug.WriteLine("Received GRN ID = " + grnId.Value);

            // Check if demand already exists
            if (db.ProductionDemandHeaders.Any(d => d.GrnId == grnId.Value))
            {
                TempData["Error"] = "❌ A Production Demand already exists for this GRN.";
                return RedirectToAction("Index");
            }

            // Check whether GRN exists
            bool exists = db.grn_master.Any(x => x.GrnId == grnId.Value);
            System.Diagnostics.Debug.WriteLine("GRN Exists = " + exists);

            if (!exists)
            {
                TempData["Error"] = "❌ GRN not found. GRN ID = " + grnId.Value;
                return RedirectToAction("Index");
            }

            // Don't use Find()
            var grn = db.grn_master
                        .FirstOrDefault(x => x.GrnId == grnId.Value);

            if (grn == null)
            {
                TempData["Error"] = "❌ Unable to load GRN. ID = " + grnId.Value;
                return RedirectToAction("Index");
            }

            var model = new ProductionDemandCreateVM
            {
                GrnId = grn.GrnId,
                GateEntryId = grn.GateEntryId ?? 0,
                GrnNo = grn.GrnNo ?? "N/A",
                BillNo = grn.BillNo ?? "N/A",

                CustomerName = db.customer_master
                    .Where(c => c.CustomerId == grn.CustomerId)
                    .Select(c => c.CustomerName)
                    .FirstOrDefault() ?? "N/A",

                SupplierName = db.supplier_master
                    .Where(s => s.SupplierId == grn.SupplierId)
                    .Select(s => s.SupplierName)
                    .FirstOrDefault() ?? "N/A",

                GateNo = grn.GateNo ?? "N/A",

                TotalPackages = db.gate_entry_package
                    .Count(p => p.GateEntryId == grn.GateEntryId),

                TotalLength = grn.TotalMeters ?? 0m,

                Packages = db.gate_entry_package
                    .Where(p => p.GateEntryId == grn.GateEntryId)
                    .Select(p => new ProductionDemandPackageVM
                    {
                        PackageId = p.Id,
                        PackageName = p.PackageName,
                        Fabric = db.gate_entry_items
                            .Where(i => i.PackageId == p.Id)
                            .Select(i => db.fabric_master
                                .Where(f => f.FabricId == i.FabricId)
                                .Select(f => f.FabricName)
                                .FirstOrDefault())
                            .FirstOrDefault() ?? "N/A",

                        Color = db.gate_entry_items
                            .Where(i => i.PackageId == p.Id)
                            .Select(i => db.color_master
                                .Where(c => c.ColorId == i.ColorId)
                                .Select(c => c.ColorName)
                                .FirstOrDefault())
                            .FirstOrDefault() ?? "N/A",

                        PackageType = "Standard",
                        PackageCount = p.TotalItems ?? 0,
                        TotalLength = p.TotalMeters ?? 0m,
                        Unit = "Meters"
                    })
                    .ToList()
            };
            ViewBag.ReadOnly = false;
            return View(model);
        }
        
        // ============================ CREATE (POST) ============================  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductionDemandCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                // Reload packages  
                var grn = db.grn_master.Find(model.GrnId);
                if (grn != null)
                {
                    model.Packages = db.gate_entry_package
                        .Where(p => p.GateEntryId == grn.GateEntryId)
                        .Select(p => new ProductionDemandPackageVM
                        {
                            PackageId = p.Id,
                            PackageName = p.PackageName ?? $"Package-{p.Id}",
                            Fabric = "N/A", // simplified for brevity; you can fetch as above  
                            Color = "N/A",
                            PackageType = "Standard",
                            PackageCount = p.TotalItems ?? 0,
                            TotalLength = p.TotalMeters ?? 0m,
                            Unit = "Meters"
                        }).ToList();
                }
                return View(model);
            }

            try
            {
                // Duplicate Protection: Check if a Production Demand already exists for this GRN  
                if (db.ProductionDemandHeaders.Any(d => d.GrnId == model.GrnId))
                {
                    ModelState.AddModelError("", "A Production Demand already exists for this GRN.");
                    // Reload packages before returning view  
                    var grnReload = db.grn_master.Find(model.GrnId);
                    if (grnReload != null)
                    {
                        model.Packages = db.gate_entry_package
                            .Where(p => p.GateEntryId == grnReload.GateEntryId)
                            .Select(p => new ProductionDemandPackageVM
                            {
                                PackageId = p.Id,
                                PackageName = p.PackageName ?? $"Package-{p.Id}",
                                Fabric = "N/A",
                                Color = "N/A",
                                PackageType = "Standard",
                                PackageCount = p.TotalItems ?? 0,
                                TotalLength = p.TotalMeters ?? 0m,
                                Unit = "Meters"
                            }).ToList();
                    }
                    return View(model);
                }

                // Auto-generate Demand Number: PD-YYYY-XXXX  
                string year = DateTime.Now.ToString("yyyy");
                int seq = db.ProductionDemandHeaders.Count() + 1; // simple, but you can do better  
                string demandNo = $"PD-{year}-{seq:D4}";

                var demand = new ProductionDemandHeader
                {
                    DemandNo = demandNo,
                    DemandDate = DateTime.Now,
                    GrnId = model.GrnId,
                    Priority = model.Priority,
                    RequiredDeliveryDate = model.RequiredDeliveryDate,
                    ProductionType = model.ProductionType,
                    Department = model.Department,
                    Remarks = model.Remarks,
                    CreatedBy = GetCurrentUserId(),
                    CreatedAt = DateTime.Now,
                    Status = "Pending"
                };

                db.ProductionDemandHeaders.Add(demand);

                // All verification & status update logic removed – only save the demand  
                db.SaveChanges();

                TempData["Success"] = $"✅ Production Demand #{demandNo} created successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Keep existing error handling pattern  
                ModelState.AddModelError("", "Error: " + ex.Message);
                // Reload packages to display the form again  
                var grnError = db.grn_master.Find(model.GrnId);
                if (grnError != null)
                {
                    model.Packages = db.gate_entry_package
                        .Where(p => p.GateEntryId == grnError.GateEntryId)
                        .Select(p => new ProductionDemandPackageVM
                        {
                            PackageId = p.Id,
                            PackageName = p.PackageName ?? $"Package-{p.Id}",
                            Fabric = "N/A",
                            Color = "N/A",
                            PackageType = "Standard",
                            PackageCount = p.TotalItems ?? 0,
                            TotalLength = p.TotalMeters ?? 0m,
                            Unit = "Meters"
                        }).ToList();
                }
                return View(model);
            }
        }

        // ============================ DETAILS (View) ============================
        [HttpGet]
        public ActionResult Details(int id)
        {
            var demand = db.ProductionDemandHeaders.Find(id);
            if (demand == null)
                return HttpNotFound();

            var grn = db.grn_master.Find(demand.GrnId);
            if (grn == null)
                return HttpNotFound();

            var model = new ProductionDemandCreateVM
            {
                GrnId = grn.GrnId,
                GrnNo = grn.GrnNo ?? "N/A",
                BillNo = grn.BillNo ?? "N/A",

                CustomerName = db.customer_master
                    .Where(c => c.CustomerId == grn.CustomerId)
                    .Select(c => c.CustomerName)
                    .FirstOrDefault() ?? "N/A",

                SupplierName = db.supplier_master
                    .Where(s => s.SupplierId == grn.SupplierId)
                    .Select(s => s.SupplierName)
                    .FirstOrDefault() ?? "N/A",

                GateNo = grn.GateNo ?? "N/A",

                TotalPackages = db.gate_entry_package
                    .Count(p => p.GateEntryId == grn.GateEntryId),

                TotalLength = grn.TotalMeters ?? 0m,

                Priority = demand.Priority,
                RequiredDeliveryDate = demand.RequiredDeliveryDate,
                ProductionType = demand.ProductionType,
                Department = demand.Department,
                Remarks = demand.Remarks,

                Packages = db.gate_entry_package
                    .Where(p => p.GateEntryId == grn.GateEntryId)
                    .Select(p => new ProductionDemandPackageVM
                    {
                        PackageId = p.Id,
                        PackageName = p.PackageName,
                        Fabric = "N/A",
                        Color = "N/A",
                        PackageType = "Standard",
                        PackageCount = p.TotalItems ?? 0,
                        TotalLength = p.TotalMeters ?? 0m,
                        Unit = "Meters"
                    })
                    .ToList()
            };

            // Default Package Name after data is loaded
            foreach (var pkg in model.Packages)
            {
                if (string.IsNullOrWhiteSpace(pkg.PackageName))
                {
                    pkg.PackageName = "Package-" + pkg.PackageId;
                }
            }

            ViewBag.ReadOnly = true;
            return View("Create", model);
        }
    }
}
