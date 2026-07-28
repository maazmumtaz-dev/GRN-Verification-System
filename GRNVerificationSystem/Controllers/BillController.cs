using DatabaseLayer;
using GRNVerificationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class BillController : Controller
    {
        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        //=========================
        // BILL LIST
        //=========================
        public ActionResult Index()
        {
            var list = db.bill_master.ToList();
            return View(list);
        }

        //=========================
        // CREATE (GET)
        //=========================
        public ActionResult Create()
        {
            BillMV model = new BillMV();

            model.BillDate = DateTime.Now;
            model.Status = "Pending";

            LoadDropdowns(model);

            return View(model);
        }

        //=========================
        // CREATE (POST)
        //=========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BillMV model)
        {
            if (ModelState.IsValid)
            {
                bill_master bill = new bill_master();

                bill.BillNo = model.BillNo;
                bill.CustomerId = model.CustomerId;
                bill.SupplierId = model.SupplierId;
                bill.BillDate = model.BillDate;
                bill.TotalPackages = model.TotalPackages;
                bill.TotalItems = model.TotalItems;
                bill.TotalMeters = model.TotalMeters;
                bill.Status = model.Status;
                bill.CreatedAt = DateTime.Now;

                db.bill_master.Add(bill);
                db.SaveChanges();

                TempData["Success"] = "Bill Saved Successfully.";

                return RedirectToAction("Index");
            }

            LoadDropdowns(model);
            return View(model);
        }

        //=========================
        // EDIT (GET)
        //=========================
        public ActionResult Edit(int id)
        {
            var bill = db.bill_master.Find(id);

            if (bill == null)
            {
                return HttpNotFound();
            }

            BillMV model = new BillMV();

            model.BillId = bill.BillId;
            model.BillNo = bill.BillNo;
            model.CustomerId = bill.CustomerId;
            model.SupplierId = bill.SupplierId;
            model.BillDate = bill.BillDate;
            model.TotalPackages = bill.TotalPackages;
            model.TotalItems = bill.TotalItems;
            model.TotalMeters = bill.TotalMeters;
            model.Status = bill.Status;
            model.CreatedAt = bill.CreatedAt;

            LoadDropdowns(model);

            return View(model);
        }

        //=========================
        // EDIT (POST)
        //=========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BillMV model)
        {
            if (ModelState.IsValid)
            {
                var bill = db.bill_master.Find(model.BillId);

                if (bill == null)
                {
                    return HttpNotFound();
                }

                bill.BillNo = model.BillNo;
                bill.CustomerId = model.CustomerId;
                bill.SupplierId = model.SupplierId;
                bill.BillDate = model.BillDate;
                bill.TotalPackages = model.TotalPackages;
                bill.TotalItems = model.TotalItems;
                bill.TotalMeters = model.TotalMeters;
                bill.Status = model.Status;

                db.SaveChanges();

                TempData["Success"] = "Bill Updated Successfully.";

                return RedirectToAction("Index");
            }

            LoadDropdowns(model);
            return View(model);
        }

        //=========================
        // DETAILS
        //=========================
        public ActionResult Details(int id)
        {
            var bill = db.bill_master.Find(id);

            if (bill == null)
            {
                return HttpNotFound();
            }

            return View(bill);
        }

        //=========================
        // DELETE (GET)
        //=========================
        public ActionResult Delete(int id)
        {
            var bill = db.bill_master.Find(id);

            if (bill == null)
            {
                return HttpNotFound();
            }

            return View(bill);
        }

        //=========================
        // DELETE (POST)
        //=========================
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var bill = db.bill_master.Find(id);

            if (bill == null)
            {
                return HttpNotFound();
            }

            db.bill_master.Remove(bill);
            db.SaveChanges();

            TempData["Success"] = "Bill Deleted Successfully.";

            return RedirectToAction("Index");
        }

        //=========================
        // LOAD DROPDOWNS
        //=========================
        private void LoadDropdowns(BillMV model)
        {
            model.CustomerList = db.customer_master
                .Select(x => new SelectListItem
                {
                    Value = x.CustomerId.ToString(),
                    Text = x.CustomerName
                }).ToList();

            model.SupplierList = db.supplier_master
                .Select(x => new SelectListItem
                {
                    Value = x.SupplierId.ToString(),
                    Text = x.SupplierName
                }).ToList();
        }
    }
}