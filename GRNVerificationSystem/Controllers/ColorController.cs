using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class ColorController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.color_master
                .Select(x => new ColorMV
                {
                    ColorId = x.ColorId,
                    ColorName = x.ColorName,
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
        public ActionResult Create(ColorMV model)
        {

            if (ModelState.IsValid)
            {

                color_master obj = new color_master();


                obj.ColorName = model.ColorName;
                obj.Status = model.Status;


                db.color_master.Add(obj);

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

            var data = db.color_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            ColorMV model = new ColorMV();


            model.ColorId = data.ColorId;
            model.ColorName = data.ColorName;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ColorMV model)
        {

            if (ModelState.IsValid)
            {

                var data = db.color_master.Find(model.ColorId);


                if (data == null)
                {
                    return HttpNotFound();
                }


                data.ColorName = model.ColorName;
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

            var data = db.color_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            ColorMV model = new ColorMV();


            model.ColorId = data.ColorId;
            model.ColorName = data.ColorName;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // DELETE GET
        //==========================

        [HttpGet]
        public ActionResult Delete(int id)
        {

            var data = db.color_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            ColorMV model = new ColorMV();


            model.ColorId = data.ColorId;
            model.ColorName = data.ColorName;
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

            var data = db.color_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            db.color_master.Remove(data);

            db.SaveChanges();


            return RedirectToAction("Index");

        }


    }
}