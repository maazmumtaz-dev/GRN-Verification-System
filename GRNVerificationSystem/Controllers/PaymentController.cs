using DatabaseLayer;
using System;
using System.Linq;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class PaymentController : Controller
    {
        private GRN_Verification_DBEntities db =
            new GRN_Verification_DBEntities();

        //=========================
        // PAYMENT LIST
        //=========================
        public ActionResult Index()
        {
            var list = db.payment_master
                .OrderByDescending(x => x.PaymentId)
                .ToList();

            return View(list);
        }

        //=========================
        // CREATE PAYMENT
        //=========================
        public ActionResult Create(int billId)
        {
            var bill = db.bill_master
                .FirstOrDefault(x => x.BillId == billId);

            if (bill == null)
            {
                return HttpNotFound();
            }

            payment_master payment = new payment_master();

            payment.BillId = bill.BillId;
            payment.PaymentDate = System.DateTime.Now;
            payment.PaymentAmount = bill.TotalMeters ?? 0;
            payment.Status = "Paid";

            int count = db.payment_master.Count() + 1;
            payment.PaymentNo = "PAY-" + count.ToString("0000");

            return View(payment);
        }
        //=====================================
        // SAVE PAYMENT
        //=====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(payment_master payment)
        {
            if (!ModelState.IsValid)
            {
                return View(payment);
            }

            // Bill Check
            var bill = db.bill_master
                .FirstOrDefault(x => x.BillId == payment.BillId);

            if (bill == null)
            {
                TempData["ErrorMessage"] = "Bill not found.";
                return RedirectToAction("Index", "Bill");
            }

            // Duplicate Payment Check
            bool alreadyPaid = db.payment_master
                .Any(x => x.BillId == payment.BillId);

            if (alreadyPaid)
            {
                TempData["ErrorMessage"] = "Payment already exists for this Bill.";
                return RedirectToAction("Index");
            }

            // Auto Values
            payment.PaymentNo = "PAY-" + (db.payment_master.Count() + 1).ToString("0000");
            payment.PaymentDate = payment.PaymentDate ?? DateTime.Now;
            payment.PaymentAmount = bill.TotalMeters ?? 0;
            payment.Status = "Paid";
            payment.CreatedBy = Convert.ToInt32(Session["UserId"] ?? 1);
            payment.CreatedAt = DateTime.Now;

            db.payment_master.Add(payment);

            // Update Bill Status
            bill.Status = "Paid";

            db.SaveChanges();

            TempData["SuccessMessage"] = "Payment saved successfully.";

            return RedirectToAction("Index");
        }
        //=========================
        // PAYMENT DETAILS
        //=========================
        public ActionResult Details(int id)
        {
            var payment = db.payment_master
                .FirstOrDefault(x => x.PaymentId == id);

            if (payment == null)
            {
                return HttpNotFound();
            }

            return View(payment);
        }
        public ActionResult BillPayment(int billId)
        {
            var payment = db.payment_master
                .FirstOrDefault(x => x.BillId == billId);

            if (payment == null)
            {
                TempData["ErrorMessage"] = "Payment not found.";
                return RedirectToAction("Index", "Bill");
            }

            return RedirectToAction("Details", new { id = payment.PaymentId });
        }
    }
}