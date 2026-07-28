using System;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class VerificationPackageController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.verification_package
                .Select(x => new VerificationPackageMV
                {

                    VerificationPackageId = x.VerificationPackageId,

                    VerificationId = x.VerificationId,

                    PackageId = x.PackageId,

                    VerifiedItems = x.VerifiedItems,

                    VerifiedMeters = x.VerifiedMeters,

                    PackageStatus = x.PackageStatus


                }).ToList();


            return View(data);

        }







        //==========================
        // CREATE GET
        //==========================

        [HttpGet]
        public ActionResult Create()
        {

            VerificationPackageMV model = new VerificationPackageMV();


            return View(model);

        }







        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VerificationPackageMV model)
        {
            if (ModelState.IsValid)
            {
                verification_package obj = new verification_package();

                obj.VerificationId = model.VerificationId;
                obj.PackageId = model.PackageId;
                obj.VerifiedItems = model.VerifiedItems;
                obj.VerifiedMeters = model.VerifiedMeters;
                obj.PackageStatus = model.PackageStatus;

                db.verification_package.Add(obj);
                db.SaveChanges();

                return RedirectToAction(
                    "Create",
                    "VerificationItem",
                    new { verificationPackageId = obj.VerificationPackageId }
                );
            }

            return View(model);
        }








        //==========================
        // EDIT GET
        //==========================

        [HttpGet]
        public ActionResult Edit(int id)
        {


            var data = db.verification_package.Find(id);



            if (data == null)
            {
                return HttpNotFound();
            }




            VerificationPackageMV model = new VerificationPackageMV();



            model.VerificationPackageId = data.VerificationPackageId;

            model.VerificationId = data.VerificationId;

            model.PackageId = data.PackageId;

            model.VerifiedItems = data.VerifiedItems;

            model.VerifiedMeters = data.VerifiedMeters;

            model.PackageStatus = data.PackageStatus;



            return View(model);


        }









        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VerificationPackageMV model)
        {


            if (ModelState.IsValid)
            {


                var data = db.verification_package
                    .Find(model.VerificationPackageId);



                if (data == null)
                {
                    return HttpNotFound();
                }




                data.VerificationId = model.VerificationId;


                data.PackageId = model.PackageId;


                data.VerifiedItems = model.VerifiedItems;


                data.VerifiedMeters = model.VerifiedMeters;


                data.PackageStatus = model.PackageStatus;



                db.SaveChanges();



                return RedirectToAction("Index");


            }



            return View(model);

        }









        //==========================
        // DETAILS
        //==========================

        public ActionResult Details(int id)
        {


            var data = db.verification_package.Find(id);



            if (data == null)
            {
                return HttpNotFound();
            }




            VerificationPackageMV model = new VerificationPackageMV();



            model.VerificationPackageId = data.VerificationPackageId;


            model.VerificationId = data.VerificationId;


            model.PackageId = data.PackageId;


            model.VerifiedItems = data.VerifiedItems;


            model.VerifiedMeters = data.VerifiedMeters;


            model.PackageStatus = data.PackageStatus;



            return View(model);


        }



        //==========================
        // DELETE
        //==========================

        public ActionResult Delete(int id)
        {
            var data = db.verification_package.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            db.verification_package.Remove(data);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}