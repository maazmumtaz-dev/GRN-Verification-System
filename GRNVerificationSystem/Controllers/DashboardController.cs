using DatabaseLayer;
using GRNVerificationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;

namespace GRNVerificationSystem.Controllers
{
    public class DashboardController : Controller
    {
        private GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        public ActionResult Index()
        {
            DashboardMV model = new DashboardMV();

            // ===========================================
            // 📊 TOTAL COUNTS
            // ===========================================
            model.TotalUsers = db.users.Count();
            model.TotalCustomers = db.customer_master.Count();
            model.TotalBills = db.bill_master.Count();
            model.TotalPackages = db.verification_package.Count();
            model.TotalGRNs = db.grn_master.Count();
            model.TotalVerifications = db.verification_master.Count();

            // ===========================================
            // ✅ ACTIVE COUNTS
            // ===========================================
            model.ActiveUsers = db.users.Count();
            model.ActivePackages = db.verification_package.Count();

            // ===========================================
            // 🔍 VERIFICATION STATUS
            // ===========================================
            model.PendingVerifications = db.verification_master.Count(x => x.Status == "Pending");
            model.CompletedVerifications = db.verification_master.Count(x => x.Status == "Completed");
            model.ApprovedVerifications = db.verification_master.Count(x => x.Status == "Approved");
            model.RejectedVerifications = db.verification_master.Count(x => x.Status == "Rejected");

            // ===========================================
            // 📋 LATEST BILLS
            // ===========================================
            model.LatestBills = db.bill_master
                .OrderByDescending(x => x.BillId)
                .Take(5)
                .ToList()
                .Select(x => new LatestBill
                {
                    Id = x.BillId,
                    BillNo = x.BillNo,
                    CustomerName = x.customer_master != null ? x.customer_master.CustomerName : "N/A",
                    SupplierName = x.supplier_master != null ? x.supplier_master.SupplierName : "N/A",
                    Date = x.BillDate ?? DateTime.Now,
                    TotalMeters = x.TotalMeters ?? 0,
                    Status = x.Status,
                    Amount = 0
                })
                .ToList();

            // ===========================================
            // 📦 LATEST VERIFICATIONS
            // ===========================================
            model.LatestVerifications = db.verification_master
                .OrderByDescending(x => x.VerificationId)
                .Take(5)
                .ToList()
                .Select(x => new LatestVerification
                {
                    Id = x.VerificationId,
                    GrnId = x.GrnId,
                    VerificationMode = x.VerificationMode,
                    Status = x.Status,
                    VerifiedDate = x.VerifiedDate ?? DateTime.Now,
                    VerifiedByName = "N/A"
                })
                .ToList();

            // ===========================================
            // ❌ MONTHLY VERIFICATION - HATAYA (Error Fix)
            // ===========================================
            // model.MonthlyVerifications = ... (Ye puri line hatao)
            model.MonthlyVerifications = new List<MonthlyVerification>(); // Empty list

            // ===========================================
            // 💰 BILL STATUS COUNTS
            // ===========================================
            model.PendingBills = db.bill_master.Count(x => x.Status == "Pending");
            model.CompletedBills = db.bill_master.Count(x => x.Status == "Completed");
            model.ApprovedBills = db.bill_master.Count(x => x.Status == "Approved");
            model.RejectedBills = db.bill_master.Count(x => x.Status == "Rejected");

            return View(model);
        }

        // ===========================================
        // 🗑️ DISPOSE
        // ===========================================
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