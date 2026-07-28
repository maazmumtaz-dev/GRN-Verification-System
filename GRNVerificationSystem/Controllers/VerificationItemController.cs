using System;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class VerificationItemController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();


        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {
            var data = db.verification_item
                .Select(x => new VerificationItemMV
                {
                    VerificationItemId = x.VerificationItemId,

                    VerificationPackageId = x.VerificationPackageId,

                    FabricId = x.FabricId,

                    ColorId = x.ColorId,

                    Length = x.Length,

                    RejectLength = x.RejectLength,

                    DefectId = x.DefectId,

                    ItemStatus = x.ItemStatus,


                    FabricName = x.fabric_master.FabricName,

                    ColorName = x.color_master.ColorName,

                    DefectName = x.defect_master.DefectName

                }).ToList();


            return View(data);
        }



        //==========================
        // CREATE GET
        //==========================

        [HttpGet]
        public ActionResult Create()
        {
            VerificationItemMV model = new VerificationItemMV();

            LoadDropdowns(model);

            return View(model);
        }




        //==========================
        // CREATE POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VerificationItemMV model)
        {

            if (!ModelState.IsValid)
            {
                LoadDropdowns(model);

                return View(model);
            }


            try
            {

                verification_item obj = new verification_item();


                obj.VerificationPackageId = model.VerificationPackageId;

                obj.FabricId = model.FabricId;

                obj.ColorId = model.ColorId;


                obj.Length = model.Length;

                obj.RejectLength = model.RejectLength;


                obj.DefectId = model.DefectId;


                obj.ItemStatus = model.ItemStatus;


                obj.CreatedAt = DateTime.Now;



                db.verification_item.Add(obj);

                db.SaveChanges();



                TempData["Success"] =
                    "Verification Item Saved Successfully";


                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {

                return Content(ex.Message);

            }

        }





        //==========================
        // EDIT GET
        //==========================

        [HttpGet]
        public ActionResult Edit(int id)
        {

            var data = db.verification_item.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            VerificationItemMV model = new VerificationItemMV();


            model.VerificationItemId = data.VerificationItemId;

            model.VerificationPackageId = data.VerificationPackageId;

            model.FabricId = data.FabricId;

            model.ColorId = data.ColorId;

            model.Length = data.Length;

            model.RejectLength = data.RejectLength;

            model.DefectId = data.DefectId;

            model.ItemStatus = data.ItemStatus;



            LoadDropdowns(model);


            return View(model);

        }



        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VerificationItemMV model)
        {

            if (ModelState.IsValid)
            {

                var data = db.verification_item
                    .Find(model.VerificationItemId);


                if (data == null)
                {
                    return HttpNotFound();
                }



                //==========================
                // SAVE HISTORY
                //==========================

                verification_history history = new verification_history();


                history.VerificationItemId = data.VerificationItemId;


                history.OldLength = data.Length;
                history.NewLength = model.Length;


                history.OldFabric = data.FabricId;
                history.NewFabric = model.FabricId;


                history.OldColor = data.ColorId;
                history.NewColor = model.ColorId;


                history.EditedDate = DateTime.Now;


                db.verification_history.Add(history);




                //==========================
                // UPDATE ITEM
                //==========================


                data.FabricId = model.FabricId;

                data.ColorId = model.ColorId;

                data.Length = model.Length;

                data.RejectLength = model.RejectLength;

                data.DefectId = model.DefectId;

                data.ItemStatus = model.ItemStatus;



                db.SaveChanges();



                TempData["Success"] =
                    "Item Updated & History Saved";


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

            var data = db.verification_item.Find(id);



            if (data == null)
            {
                return HttpNotFound();
            }



            VerificationItemMV model = new VerificationItemMV();


            model.VerificationItemId = data.VerificationItemId;

            model.VerificationPackageId = data.VerificationPackageId;

            model.Length = data.Length;

            model.RejectLength = data.RejectLength;

            model.ItemStatus = data.ItemStatus;


            model.FabricName = data.fabric_master?.FabricName;

            model.ColorName = data.color_master?.ColorName;

            model.DefectName = data.defect_master?.DefectName;



            return View(model);

        }







        //==========================
        // DELETE
        //==========================

        public ActionResult Delete(int id)
        {

            var data = db.verification_item.Find(id);



            if (data == null)
            {
                return HttpNotFound();
            }



            db.verification_item.Remove(data);


            db.SaveChanges();



            TempData["Success"] =
                "Verification Item Deleted Successfully";


            return RedirectToAction("Index");

        }







        //==========================
        // DROPDOWN LOAD
        //==========================

        private void LoadDropdowns(VerificationItemMV model)
        {


            model.FabricList = db.fabric_master
                .Select(x => new SelectListItem
                {
                    Value = x.FabricId.ToString(),
                    Text = x.FabricName

                }).ToList();



            model.ColorList = db.color_master
                .Select(x => new SelectListItem
                {
                    Value = x.ColorId.ToString(),
                    Text = x.ColorName

                }).ToList();




            model.DefectList = db.defect_master
                .Select(x => new SelectListItem
                {
                    Value = x.DefectId.ToString(),
                    Text = x.DefectName

                }).ToList();




            model.PackageList = db.verification_package
                .Select(x => new SelectListItem
                {
                    Value = x.VerificationPackageId.ToString(),

                    Text = "Package # " + x.PackageId

                }).ToList();

        }


    }
}