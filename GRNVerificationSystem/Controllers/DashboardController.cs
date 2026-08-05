using DatabaseLayer;
using GRNVerificationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class DashboardController : Controller
    {
        private GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        public ActionResult Index()
        {
            DashboardMV model = new DashboardMV();

            try
            {
                // ===========================================
                // 📊 STATISTICS - COUNT FROM DATABASE
                // ===========================================

                // Card 1: Total Customers
                model.TotalCustomers = db.customer_master?.Count() ?? 0;
                model.CustomersDescription = "Registered customers";

                // Card 2: Total Bills
                model.TotalBills = db.bill_master?.Count() ?? 0;
                model.BillsDescription = "Generated bills";

                // Card 3: Total Verifications
                model.TotalVerifications = db.verification_master?.Count() ?? 0;
                model.VerificationsDescription = "Completed verifications";

                // Card 4: Total Gate Entries
                model.TotalGateEntries = db.gate_entry_master?.Count() ?? 0;
                model.GateEntriesDescription = "Gate entry records";
            }
            catch (Exception ex)
            {
                // Debug ke liye
                System.Diagnostics.Debug.WriteLine(ex.Message);

                model.TotalCustomers = 0;
                model.TotalBills = 0;
                model.TotalVerifications = 0;
                model.TotalGateEntries = 0;

                model.CustomersDescription = "Registered customers";
                model.BillsDescription = "Generated bills";
                model.VerificationsDescription = "Completed verifications";
                model.GateEntriesDescription = "Gate entry records";
            }
            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}