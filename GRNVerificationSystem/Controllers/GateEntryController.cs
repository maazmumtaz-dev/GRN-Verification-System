using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class GateEntryController : Controller
    {

        private GRN_Verification_DBEntities db =
            new GRN_Verification_DBEntities();


        //=========================================================
        // INDEX
        //=========================================================

        public ActionResult Index()
        {
            var list = db.gate_entry_master
                .OrderByDescending(x => x.Id)
                .Select(x => new GateEntryListMV
                {
                    Id = x.Id,

                    GateEntryNo = x.GateEntryNo,

                    EntryDate = x.EntryDate,

                    CustomerName = x.customer_master.CustomerName,

                    SupplierName = x.supplier_master.SupplierName,

                    VehicleNo = x.VehicleNo,

                    DriverName = x.DriverName,
                    TotalQuantity = x.TotalQuantity,

                    Status = x.Status,

                    CreatedDate = x.CreatedDate

                })
                .ToList();


            return View(list);
        }



        //=========================================================
        // CREATE GET
        //=========================================================

        [HttpGet]
        public ActionResult Create()
        {

            GateEntryMV model = new GateEntryMV();


            model.GrnNo = GenerateGateEntryNo();


            LoadDropdowns(model);


            return View(model);

        }



        //=========================================================
        // CREATE POST
        //=========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GateEntryMV model)
        {

            try
            {

                if (model.Packages == null || model.Packages.Count == 0)
                {
                    ModelState.AddModelError(
                        "",
                        "Please add package first."
                    );
                }



                if (!ModelState.IsValid)
                {
                    LoadDropdowns(model);
                    return View(model);
                }



                //==============================
                // MASTER SAVE
                //==============================


                gate_entry_master gate =
                    new gate_entry_master();


                gate.GateEntryNo =
                    model.GrnNo;


                gate.BillNumber =
                    model.BillNo;


                gate.GatePassNo =
                    model.GateNo;



                gate.CustomerId = model.CustomerId;


                gate.SupplierId =
                    model.SupplierId;



                gate.DriverName =
                    model.DriverName;



                gate.DriverPhone =
                    model.DriverPhone;



                gate.VehicleNo =
                    model.VehicleNo;



                gate.EntryDate =
                    DateTime.Now;

                gate.TotalQuantity =
                    model.TotalMeters ?? 0;

                gate.Status =
                    "Pending";



                gate.CreatedDate =
                    DateTime.Now;



                db.gate_entry_master.Add(gate);

                db.SaveChanges();





                //==============================
                // PACKAGE SAVE
                //==============================
                System.Diagnostics.Debug.WriteLine(
    "Package Count = " + model.Packages.Count
);

                foreach (var package in model.Packages)
                {
                    System.Diagnostics.Debug.WriteLine(
    "Package Name = " + package.PackageName
);


                    gate_entry_package packageDb =
                        new gate_entry_package();



                    packageDb.GateEntryId =
                        gate.Id;



                    packageDb.PackageTypeId =
     package.PackageTypeId ?? 0;


                    packageDb.PackageName =
                        package.PackageName;



                    packageDb.TotalItems =
                        package.TotalItems;



                    packageDb.SequenceNo =
                        package.SequenceNo;



                    packageDb.TotalMeters =
                        package.TotalMeters;



                    db.gate_entry_package.Add(packageDb);

                    db.SaveChanges();






                    //==============================
                    // ITEM SAVE
                    //==============================


                    if (package.Items != null)
                    {

                        foreach (var item in package.Items)
                        {


                            // Product FK Check
                            if (item.ProductId <= 0)
                            {
                                throw new Exception(
                                  "Please select Product."
                                );
                            }




                            gate_entry_items itemDb =
                                new gate_entry_items();



                            itemDb.GateEntryId =
                                gate.Id;



                            itemDb.PackageId =
                                packageDb.Id;



                            itemDb.FabricId =
                                item.FabricId;



                            itemDb.ProductId =
     item.ProductId;



                            itemDb.ColorId =
                                item.ColorId;



                            itemDb.UnitId =
                                item.UnitId;



                            itemDb.Quantity =
                                item.Quantity;



                            itemDb.Length =
                                item.Length;



                            itemDb.TotalMeters =
                                item.TotalMeters;



                            itemDb.CreatedDate =
                                DateTime.Now;



                            db.gate_entry_items.Add(itemDb);


                        }


                        db.SaveChanges();

                    }


                }





                TempData["Success"] =
                    "Gate Entry Saved Successfully.";



                return RedirectToAction("Index");


            }
            catch (Exception ex)
            {


                string error =
                    ex.InnerException?.InnerException?.Message
                    ?? ex.Message;



                ModelState.AddModelError(
                    "",
                    error
                );


                LoadDropdowns(model);


                return View(model);

            }


        }
        //=========================================================
        // EDIT GET
        //=========================================================

        [HttpGet]
        public ActionResult Edit(int id)
        {

            var gate = db.gate_entry_master.Find(id);


            if (gate == null)
            {
                return HttpNotFound();
            }



            GateEntryMV model = new GateEntryMV();


            model.Id = gate.Id;

            model.GrnNo = gate.GateEntryNo;

            model.BillNo = gate.BillNumber;

            model.GateNo = gate.GatePassNo;


            model.CustomerId = gate.CustomerId;


            model.SupplierId = gate.SupplierId;


            model.DriverName = gate.DriverName;

            model.DriverPhone = gate.DriverPhone;

            model.VehicleNo = gate.VehicleNo;


            model.TotalMeters = gate.TotalQuantity;



            model.Packages = new List<GateEntryPackageMV>();



            var packages =
                db.gate_entry_package
                .Where(x => x.GateEntryId == id)
                .ToList();



            foreach (var p in packages)
            {

                GateEntryPackageMV package =
                    new GateEntryPackageMV();


                package.Id = p.Id;


                package.PackageTypeId =
                    p.PackageTypeId;


                package.PackageName =
                    p.PackageName;


                package.TotalItems =
                    p.TotalItems;


                package.SequenceNo =
                    p.SequenceNo;


                package.TotalMeters =
                    p.TotalMeters;



                package.Items =
                    new List<GateEntryItemMV>();



                var items =
                    db.gate_entry_items
                    .Where(x => x.PackageId == p.Id)
                    .ToList();



                foreach (var i in items)
                {

                    package.Items.Add(new GateEntryItemMV
                    {

                        Id = i.Id,

                        GateEntryId = i.GateEntryId,

                        FabricId = i.FabricId,

                        ProductId = i.ProductId,

                        ColorId = i.ColorId,

                        UnitId = i.UnitId,

                        Quantity = i.Quantity,

                        Length = i.Length,

                        TotalMeters = i.TotalMeters

                    });

                }


                model.Packages.Add(package);

            }



            LoadDropdowns(model);


            return View("Create", model);

        }





        //=========================================================
        // EDIT POST
        //=========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GateEntryMV model)
        {

            try
            {

                if (!ModelState.IsValid)
                {
                    LoadDropdowns(model);
                    return View("Create", model);
                }



                var gate =
                    db.gate_entry_master.Find(model.Id);



                if (gate == null)
                {
                    return HttpNotFound();
                }



                gate.BillNumber =
                    model.BillNo;


                gate.GatePassNo =
                    model.GateNo;


                gate.CustomerId =
                    model.CustomerId ?? 0;


                gate.SupplierId =
                    model.SupplierId;


                gate.DriverName =
                    model.DriverName;


                gate.DriverPhone =
                    model.DriverPhone;


                gate.VehicleNo =
                    model.VehicleNo;


                gate.TotalQuantity =
                    model.TotalMeters ?? 0;



                db.SaveChanges();



                TempData["Success"] =
                    "Gate Entry Updated Successfully.";



                return RedirectToAction("Index");


            }
            catch (Exception ex)
            {

                string error =
                    ex.InnerException?.InnerException?.Message
                    ?? ex.Message;


                ModelState.AddModelError("", error);


                LoadDropdowns(model);


                return View("Create", model);

            }

        }





        //=========================================================
        // DELETE
        //=========================================================

        [HttpPost]
        public ActionResult Delete(int id)
        {

            var gate =
                db.gate_entry_master.Find(id);



            if (gate == null)
            {
                return Json(new { success = false });
            }




            var packages =
                db.gate_entry_package
                .Where(x => x.GateEntryId == id)
                .ToList();



            foreach (var p in packages)
            {

                var items =
                    db.gate_entry_items
                    .Where(x => x.PackageId == p.Id)
                    .ToList();


                db.gate_entry_items.RemoveRange(items);

            }




            db.gate_entry_package.RemoveRange(packages);


            db.gate_entry_master.Remove(gate);



            db.SaveChanges();



            return Json(new
            {
                success = true
            });

        }





        //=========================================================
        // LOAD DROPDOWNS
        //=========================================================

        private void LoadDropdowns(GateEntryMV model)
        {


            model.CustomerList =
                db.customer_master
                .Select(x => new SelectListItem
                {
                    Value = x.CustomerId.ToString(),
                    Text = x.CustomerName

                }).ToList();



            model.SupplierList =
                db.supplier_master
                .Select(x => new SelectListItem
                {
                    Value = x.SupplierId.ToString(),
                    Text = x.SupplierName

                }).ToList();




            model.PackageTypeList =
                db.package_type_master
                .Select(x => new SelectListItem
                {
                    Value = x.PackageTypeId.ToString(),
                    Text = x.PackageTypeName

                }).ToList();




            model.FabricList =
                db.fabric_master
                .Select(x => new SelectListItem
                {
                    Value = x.FabricId.ToString(),
                    Text = x.FabricName

                }).ToList();
            model.ProductList =
      db.product_master
      .Where(x => x.is_active == true)
      .Select(x => new SelectListItem
      {
          Value = x.product_id.ToString(),
          Text = x.product_name
      })
      .ToList();



            model.ColorList =
                db.color_master
                .Select(x => new SelectListItem
                {
                    Value = x.ColorId.ToString(),
                    Text = x.ColorName

                }).ToList();




            model.UnitList =
                db.unit_master
                .Select(x => new SelectListItem
                {
                    Value = x.UnitId.ToString(),
                    Text = x.UnitName

                }).ToList();

        }





        //=========================================================
        // GENERATE NUMBER
        //=========================================================

        private string GenerateGateEntryNo()
        {

            int count =
                db.gate_entry_master.Count() + 1;



            return "GE-" +
                DateTime.Now.ToString("yyyyMMdd")
                +
                "-"
                +
                count.ToString("0000");

        }





        //=========================================================
        // DISPOSE
        //=========================================================

        protected override void Dispose(bool disposing)
        {

            if (disposing)
            {
                db.Dispose();
            }


            base.Dispose(disposing);

        }


    }
}