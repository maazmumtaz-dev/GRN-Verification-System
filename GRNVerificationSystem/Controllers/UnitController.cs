using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class UnitController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.unit_master
                .Select(x => new UnitMV
                {
                    UnitId = x.UnitId,
                    UnitName = x.UnitName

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
        public ActionResult Create(UnitMV model)
        {

            if (ModelState.IsValid)
            {

                unit_master obj = new unit_master();


                obj.UnitName = model.UnitName;


                db.unit_master.Add(obj);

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

            var data = db.unit_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            UnitMV model = new UnitMV();


            model.UnitId = data.UnitId;
            model.UnitName = data.UnitName;


            return View(model);

        }





        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UnitMV model)
        {

            if (ModelState.IsValid)
            {

                var data = db.unit_master.Find(model.UnitId);


                if (data == null)
                {
                    return HttpNotFound();
                }


                data.UnitName = model.UnitName;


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

            var data = db.unit_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            UnitMV model = new UnitMV();


            model.UnitId = data.UnitId;
            model.UnitName = data.UnitName;


            return View(model);

        }





        //==========================
        // DELETE GET
        //==========================

        [HttpGet]
        public ActionResult Delete(int id)
        {

            var data = db.unit_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            UnitMV model = new UnitMV();


            model.UnitId = data.UnitId;
            model.UnitName = data.UnitName;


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

            var data = db.unit_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            db.unit_master.Remove(data);

            db.SaveChanges();


            return RedirectToAction("Index");

        }


    }
}