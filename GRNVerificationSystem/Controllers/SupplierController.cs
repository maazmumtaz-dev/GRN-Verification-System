using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class SupplierController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.supplier_master
                .Select(x => new SupplierMV
                {
                    SupplierId = x.SupplierId,
                    SupplierName = x.SupplierName,
                    Phone = x.Phone,
                    Address = x.Address,
                    Status = x.Status
                }).ToList();


            return View(data);

        }


        [HttpGet]
        public ActionResult Create(string name = "", string phone = "", string address = "", bool? status = null)
        {
            SupplierMV model = new SupplierMV();

            model.SupplierName = name;
            model.Phone = phone;
            model.Address = address;

            if (status.HasValue)
                model.Status = status;

            return View(model);
        }


        //==========================
        // CREATE POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SupplierMV model)
        {

            if (ModelState.IsValid)
            {

                supplier_master obj = new supplier_master();


                obj.SupplierName = model.SupplierName;
                obj.Phone = model.Phone;
                obj.Address = model.Address;
                obj.Status = model.Status;


                db.supplier_master.Add(obj);
                db.SaveChanges();

                return RedirectToAction("Create", "Customer");

            }


            return View(model);

        }





        //==========================
        // EDIT GET
        //==========================

        [HttpGet]
        public ActionResult Edit(int id)
        {

            var data = db.supplier_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            SupplierMV model = new SupplierMV();


            model.SupplierId = data.SupplierId;
            model.SupplierName = data.SupplierName;
            model.Phone = data.Phone;
            model.Address = data.Address;
            model.Status = data.Status;


            return View(model);

        }





        //==========================
        // EDIT POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SupplierMV model)
        {

            if (ModelState.IsValid)
            {

                var data = db.supplier_master
                    .Find(model.SupplierId);


                if (data == null)
                {
                    return HttpNotFound();
                }


                data.SupplierName = model.SupplierName;
                data.Phone = model.Phone;
                data.Address = model.Address;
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

            var data = db.supplier_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            SupplierMV model = new SupplierMV();


            model.SupplierId = data.SupplierId;
            model.SupplierName = data.SupplierName;
            model.Phone = data.Phone;
            model.Address = data.Address;
            model.Status = data.Status;


            return View(model);

        }
        [HttpPost]
        public ActionResult OpenFromCustomer(CustomerMV model)
        {
            Session["CustomerData"] = model;

            return RedirectToAction("Create", new
            {
                name = model.CustomerName,
                phone = model.Phone,
                address = model.Address,
                status = model.Status
            });
        }





        //==========================
        // DELETE GET
        //==========================

        [HttpGet]
        public ActionResult Delete(int id)
        {

            var data = db.supplier_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            SupplierMV model = new SupplierMV();


            model.SupplierId = data.SupplierId;
            model.SupplierName = data.SupplierName;
            model.Phone = data.Phone;
            model.Address = data.Address;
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

            var data = db.supplier_master.Find(id);


            if (data == null)
            {
                return HttpNotFound();
            }


            db.supplier_master.Remove(data);

            db.SaveChanges();


            return RedirectToAction("Index");

        }


    }
}