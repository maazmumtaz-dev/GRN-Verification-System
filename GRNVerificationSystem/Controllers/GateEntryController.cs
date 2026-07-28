using System;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class GateEntryController : Controller
    {
        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();


        //==============================
        // INDEX
        //==============================
        public ActionResult Index()
        {
            var data = db.grn_master
                .Select(x => new GRNMV
                {
                    GrnId = x.GrnId,
                    GrnNo = x.GrnNo,
                    BillNo = x.BillNo,
                    GateNo = x.GateNo,

                    CustomerId = x.CustomerId,
                    SupplierId = x.SupplierId,

                    DriverName = x.DriverName,
                    VehicleNo = x.VehicleNo,

                    TotalMeters = x.TotalMeters,

                    EntryDate = x.EntryDate,
                    Status = x.Status

                })
                .OrderByDescending(x => x.GrnId)
                .ToList();


            return View(data);
        }



        //==============================
        // CREATE GET
        //==============================
        [HttpGet]
        public ActionResult Create()
        {
            GRNMV model = new GRNMV();


            model.GrnNo = GenerateGRNNo();


            LoadDropdowns(model);


            return View(model);
        }




        //==============================
        // CREATE POST
        //==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GRNMV model)
        {

            if (!ModelState.IsValid)
            {
                LoadDropdowns(model);

                return View(model);
            }



            grn_master master = new grn_master();



            // AUTO NUMBER
            master.GrnNo = GenerateGRNNo();


            master.BillNo = model.BillNo;

            master.GateNo = model.GateNo;


            master.CustomerId = model.CustomerId;

            master.SupplierId = model.SupplierId;


            master.DriverName = model.DriverName;

            master.DriverPhone = model.DriverPhone;


            master.VehicleNo = model.VehicleNo;


            master.TotalMeters = model.TotalMeters;



            master.EntryDate = DateTime.Now.Date;

            master.EntryTime = DateTime.Now.TimeOfDay;


            master.Status = "Pending";


            master.CreatedAt = DateTime.Now;



            if (Session["UserId"] != null)
            {
                master.CreatedBy =
                Convert.ToInt32(Session["UserId"]);
            }



            db.grn_master.Add(master);

            db.SaveChanges();




            //==============================
            // PACKAGE SAVE
            //==============================

            if (model.Packages != null)
            {

                foreach (var pkg in model.Packages)
                {

                    grn_package package = new grn_package();



                    package.GrnId = master.GrnId;


                    package.PackageTypeId = pkg.PackageTypeId;


                    package.PackageName = pkg.PackageName;


                    package.TotalItems = pkg.TotalItems;


                    package.TotalMeters = pkg.TotalMeters;


                    package.SequenceNo = pkg.SequenceNo;


                    package.Status = "Pending";


                    package.CreatedAt = DateTime.Now;



                    db.grn_package.Add(package);


                    db.SaveChanges();




                    //==============================
                    // ITEM SAVE
                    //==============================

                    if (pkg.Items != null)
                    {

                        foreach (var item in pkg.Items)
                        {


                            grn_item obj = new grn_item();



                            obj.PackageId = package.PackageId;


                            obj.FabricId = item.FabricId;


                            obj.ColorId = item.ColorId;


                            obj.UnitId = item.UnitId;


                            obj.Quantity = item.Quantity;


                            obj.Length = item.Length;


                            obj.TotalMeters = item.TotalMeters;



                            obj.Status = "Pending";


                            obj.CreatedAt = DateTime.Now;



                            db.grn_item.Add(obj);

                        }


                        db.SaveChanges();

                    }


                }


            }



            return RedirectToAction("Index");

        }






        //==============================
        // AUTO GRN NUMBER
        //==============================
        private string GenerateGRNNo()
        {

            var last =
                db.grn_master
                .OrderByDescending(x => x.GrnId)
                .FirstOrDefault();



            if (last == null)
            {
                return "0001";
            }



            int number =
                Convert.ToInt32(last.GrnNo);



            number++;



            return number.ToString("0000");

        }






        //==============================
        // DROPDOWNS
        //==============================
        private void LoadDropdowns(GRNMV model)
        {


            model.CustomerList =
                db.customer_master.Select(x => new SelectListItem
                {
                    Value = x.CustomerId.ToString(),
                    Text = x.CustomerName

                }).ToList();




            model.SupplierList =
                db.supplier_master.Select(x => new SelectListItem
                {
                    Value = x.SupplierId.ToString(),
                    Text = x.SupplierName

                }).ToList();




            model.PackageTypeList =
                db.package_type_master.Select(x => new SelectListItem
                {
                    Value = x.PackageTypeId.ToString(),
                    Text = x.PackageTypeName

                }).ToList();




            model.FabricList =
                db.fabric_master.Select(x => new SelectListItem
                {
                    Value = x.FabricId.ToString(),
                    Text = x.FabricName

                }).ToList();




            model.ColorList =
                db.color_master.Select(x => new SelectListItem
                {
                    Value = x.ColorId.ToString(),
                    Text = x.ColorName

                }).ToList();




            model.UnitList =
                db.unit_master.Select(x => new SelectListItem
                {
                    Value = x.UnitId.ToString(),
                    Text = x.UnitName

                }).ToList();

        }


    }
}