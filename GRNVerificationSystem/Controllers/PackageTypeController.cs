using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class PackageTypeController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.package_type_master
                .Select(x => new PackageTypeMV
                {
                    PackageTypeId = x.PackageTypeId,
                    PackageTypeName = x.PackageTypeName,
                    Status = x.Status
                }).ToList();


            return View(data);

        }





        //==========================
        // CREATE GET
        //==========================

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }





        //==========================
        // CREATE POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PackageTypeMV model)
        {

            if (ModelState.IsValid)
            {

                package_type_master obj = new package_type_master();


                obj.PackageTypeName = model.PackageTypeName;
                obj.Status = model.Status;


                db.package_type_master.Add(obj);

                db.SaveChanges();


                return RedirectToAction("Index");

            }


            return View(model);

        }





        //==========================
        // EDIT GET
        //==========================

        [HttpGet]
        public ActionResult Edit(int id)
        {

            var data = db.package_type_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            PackageTypeMV model = new PackageTypeMV();


            model.PackageTypeId = data.PackageTypeId;
            model.PackageTypeName = data.PackageTypeName;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PackageTypeMV model)
        {

            if (ModelState.IsValid)
            {

                var data = db.package_type_master
                    .Find(model.PackageTypeId);


                if (data == null)
                {
                    return HttpNotFound();
                }


                data.PackageTypeName = model.PackageTypeName;
                data.Status = model.Status;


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

            var data = db.package_type_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            PackageTypeMV model = new PackageTypeMV();


            model.PackageTypeId = data.PackageTypeId;
            model.PackageTypeName = data.PackageTypeName;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // DELETE GET
        //==========================

        [HttpGet]
        public ActionResult Delete(int id)
        {

            var data = db.package_type_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            PackageTypeMV model = new PackageTypeMV();


            model.PackageTypeId = data.PackageTypeId;
            model.PackageTypeName = data.PackageTypeName;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // DELETE POST
        //==========================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {

            var data = db.package_type_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            db.package_type_master.Remove(data);

            db.SaveChanges();


            return RedirectToAction("Index");

        }


    }
}