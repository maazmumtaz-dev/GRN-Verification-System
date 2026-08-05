using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class CustomerController : Controller
    {
        private GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        //==========================
        // INDEX
        //==========================
        public ActionResult Index()
        {
            var data = db.customer_master.Select(x => new CustomerMV
            {
                CustomerId = x.CustomerId,
                CustomerCode = x.CustomerCode,
                CustomerName = x.CustomerName,
                Phone = x.Phone,
                Address = x.Address,
                Status = x.Status
            }).ToList();

            return View(data);
        }

        //==========================
        // CREATE (GET)
        //==========================
        [HttpGet]
        public ActionResult Create()
        {
            CustomerMV model = new CustomerMV();

            if (Session["CustomerData"] != null)
            {
                model = (CustomerMV)Session["CustomerData"];
            }

            return View(model);
        }

        //==========================
        // CREATE (POST)
        //==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CustomerMV model)
        {
            if (ModelState.IsValid)
            {
                customer_master obj = new customer_master();

                obj.CustomerCode = model.CustomerCode;
                obj.CustomerName = model.CustomerName;
                obj.Phone = model.Phone;
                obj.Address = model.Address;
                obj.Status = model.Status;

                db.customer_master.Add(obj);
                db.SaveChanges();

                // Customer save hone ke baad session clear
                Session.Remove("CustomerData");

                return RedirectToAction("Index");
            }

            return View(model);
        }

        //==========================
        // EDIT (GET)
        //==========================
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var data = db.customer_master.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            CustomerMV model = new CustomerMV
            {
                CustomerId = data.CustomerId,
                CustomerCode = data.CustomerCode,
                CustomerName = data.CustomerName,
                Phone = data.Phone,
                Address = data.Address,
                Status = data.Status
            };

            return View(model);
        }

        //==========================
        // EDIT (POST)
        //==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CustomerMV model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var data = db.customer_master.Find(model.CustomerId);

            if (data == null)
            {
                return HttpNotFound();
            }

            data.CustomerCode = model.CustomerCode;
            data.CustomerName = model.CustomerName;
            data.Phone = model.Phone;
            data.Address = model.Address;
            data.Status = model.Status;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        //==========================
        // DETAILS
        //==========================
        public ActionResult Details(int id)
        {
            var data = db.customer_master.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            CustomerMV model = new CustomerMV
            {
                CustomerId = data.CustomerId,
                CustomerCode = data.CustomerCode,
                CustomerName = data.CustomerName,
                Phone = data.Phone,
                Address = data.Address,
                Status = data.Status
            };

            return View(model);
        }

        //==========================
        // DELETE (GET)
        //==========================
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var data = db.customer_master.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            CustomerMV model = new CustomerMV
            {
                CustomerId = data.CustomerId,
                CustomerCode = data.CustomerCode,
                CustomerName = data.CustomerName,
                Phone = data.Phone,
                Address = data.Address,
                Status = data.Status
            };

            return View(model);
        }

        //==========================
        // DELETE (POST)
        //==========================
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var data = db.customer_master.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            db.customer_master.Remove(data);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}