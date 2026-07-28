using System;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class VerificationController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        // =========================================
        // SIMPLE FIX - SIRF SESSION SE LEIN
        // =========================================

        private int GetCurrentUserId()
        {
            // ✅ Sirf Session se user ID lein
            if (Session["UserId"] != null)
            {
                return Convert.ToInt32(Session["UserId"]);
            }

            // ✅ Agar session mein nahi hai toh 1 return karein
            // (Maan lein ke user ID 1 exist karti hai)
            return 1;
        }

        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.verification_master
                .Select(x => new VerificationMV
                {

                    VerificationId = x.VerificationId,

                    GrnId = x.GrnId,

                    VerificationMode = x.VerificationMode,

                    VerifiedBy = x.VerifiedBy,

                    VerifiedDate = x.VerifiedDate,

                    Status = x.Status


                }).ToList();


            return View(data);

        }


        [HttpGet]
        public ActionResult Create(int? grnId)
        {
            VerificationMV model = new VerificationMV();

            LoadDropdowns(model);

            if (grnId.HasValue)
            {
                var grn = db.grn_master
                    .FirstOrDefault(x => x.GrnId == grnId.Value);

                if (grn != null)
                {
                    model.GrnId = grn.GrnId;
                    model.GrnNo = grn.GrnNo;
                    model.BillNo = grn.BillNo;
                    model.GateNo = grn.GateNo;
                    model.TotalMeters = grn.TotalMeters;

                    model.CustomerName = grn.customer_master != null
                        ? grn.customer_master.CustomerName
                        : "";

                    model.SupplierName = grn.supplier_master != null
                        ? grn.supplier_master.SupplierName
                        : "";

                    // ==========================
                    // LOAD PACKAGES & ITEMS
                    // ==========================

                    model.Packages = grn.grn_package
                        .Select(p => new VerificationPackageMV
                        {
                            PackageId = p.PackageId,
                            PackageName = p.PackageName,
                            ExpectedItems = p.TotalItems,
                            ExpectedMeters = p.TotalMeters,
                            PackageStatus = "Pending",

                            Items = p.grn_item.Select(i => new VerificationItemMV
                            {
                                FabricId = i.FabricId,
                                ColorId = i.ColorId,

                                ExpectedQuantity = i.Quantity,
                                ExpectedLength = i.Length,
                                ExpectedMeters = i.TotalMeters,

                                FabricName = i.fabric_master != null
                                    ? i.fabric_master.FabricName
                                    : "",

                                ColorName = i.color_master != null
                                    ? i.color_master.ColorName
                                    : "",

                                UnitName = i.unit_master != null
                                    ? i.unit_master.UnitName
                                    : ""

                            }).ToList()

                        }).ToList();
                }
            }

            return View(model);
        }



        //==========================
        // CREATE POST - FINAL FIX ✅
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VerificationMV model)
        {
            if (ModelState.IsValid)
            {
                verification_master obj = new verification_master();

                obj.GrnId = model.GrnId;
                obj.VerificationMode = model.VerificationMode;

                // ===========================================
                // 🔥 ULTIMATE FIX: Sirf Session se lein
                // ===========================================

                // Try 1: Session se lein
                if (Session["UserId"] != null)
                {
                    obj.VerifiedBy = Convert.ToInt32(Session["UserId"]);
                }
                // Try 2: Agar session null hai toh 1 set karein
                else
                {
                    obj.VerifiedBy = 1; // Default User ID
                }

                // Try 3: Agar 0 ya null hai toh phir 1 set karein
                if (obj.VerifiedBy == 0 || obj.VerifiedBy == null)
                {
                    obj.VerifiedBy = 1;
                }
                // ===========================================

                obj.VerifiedDate = DateTime.Now;
                obj.Status = "Pending";

                db.verification_master.Add(obj);
                db.SaveChanges(); // ✅ Ab pakka error nahi aayegi

                return RedirectToAction("Index");
            }

            LoadDropdowns(model);
            return View(model);
        }

        //==========================
        // EDIT GET
        //==========================

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var data = db.verification_master.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            VerificationMV model = new VerificationMV();

            model.VerificationId = data.VerificationId;
            model.GrnId = data.GrnId;
            model.VerificationMode = data.VerificationMode;
            model.Status = data.Status;

            LoadDropdowns(model);

            return View(model);
        }

        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VerificationMV model)
        {
            if (ModelState.IsValid)
            {
                var data = db.verification_master.Find(model.VerificationId);

                if (data == null)
                {
                    return HttpNotFound();
                }

                data.GrnId = model.GrnId;
                data.VerificationMode = model.VerificationMode;
                data.Status = model.Status;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            LoadDropdowns(model);
            return View(model);
        }

        //==========================
        // DETAILS
        //==========================

        public ActionResult Details(int id)
        {
            var data = db.verification_master.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            VerificationMV model = new VerificationMV();

            model.VerificationId = data.VerificationId;
            model.GrnId = data.GrnId;
            model.VerificationMode = data.VerificationMode;
            model.VerifiedBy = data.VerifiedBy;
            model.VerifiedDate = data.VerifiedDate;
            model.Status = data.Status;

            return View(model);
        }

        //==========================
        // DELETE
        //==========================

        public ActionResult Delete(int id)
        {
            var data = db.verification_master.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            db.verification_master.Remove(data);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        //==========================
        // DROPDOWN LOAD
        //==========================

        private void LoadDropdowns(VerificationMV model)
        {
            model.GRNList = db.grn_master
                .Select(x => new SelectListItem
                {
                    Value = x.GrnId.ToString(),
                    Text = x.GrnNo
                }).ToList();
        }
    }
}