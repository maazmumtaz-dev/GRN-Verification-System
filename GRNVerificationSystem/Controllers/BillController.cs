using DatabaseLayer;
using System.Linq;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class BillController : Controller
    {
        private GRN_Verification_DBEntities db =
            new GRN_Verification_DBEntities();

        // ==========================
        // BILL LIST
        // ==========================
        public ActionResult Index()
        {
            var bills = db.bill_master.ToList();

            return View(bills);
        }

        // ==========================
        // BILL DETAILS
        // ==========================
        public ActionResult Details(int id)
        {
            var bill = db.bill_master
                .FirstOrDefault(x => x.BillId == id);

            if (bill == null)
            {
                return HttpNotFound();
            }

            // Payment check
            ViewBag.Payment = db.payment_master
                .FirstOrDefault(x => x.BillId == id);

            return View(bill);
        }
    }
}