using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class FabricController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.fabric_master
                .Select(x => new FabricMV
                {
                    FabricId = x.FabricId,
                    FabricCode = x.FabricCode,
                    FabricName = x.FabricName,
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
        public ActionResult Create(FabricMV model)
        {

            if (ModelState.IsValid)
            {

                fabric_master obj = new fabric_master();


                obj.FabricCode = model.FabricCode;
                obj.FabricName = model.FabricName;
                obj.Status = model.Status;


                db.fabric_master.Add(obj);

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

            var data = db.fabric_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            FabricMV model = new FabricMV();


            model.FabricId = data.FabricId;
            model.FabricCode = data.FabricCode;
            model.FabricName = data.FabricName;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(FabricMV model)
        {

            if (ModelState.IsValid)
            {

                var data = db.fabric_master.Find(model.FabricId);


                if (data == null)
                {
                    return HttpNotFound();
                }


                data.FabricCode = model.FabricCode;
                data.FabricName = model.FabricName;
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

            var data = db.fabric_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            FabricMV model = new FabricMV();


            model.FabricId = data.FabricId;
            model.FabricCode = data.FabricCode;
            model.FabricName = data.FabricName;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // DELETE GET
        //==========================

        [HttpGet]
        public ActionResult Delete(int id)
        {

            var data = db.fabric_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            FabricMV model = new FabricMV();


            model.FabricId = data.FabricId;
            model.FabricCode = data.FabricCode;
            model.FabricName = data.FabricName;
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

            var data = db.fabric_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            db.fabric_master.Remove(data);

            db.SaveChanges();


            return RedirectToAction("Index");

        }


    }
}