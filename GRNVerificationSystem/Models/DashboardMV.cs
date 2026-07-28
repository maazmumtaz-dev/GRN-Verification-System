using System;
using System.Collections.Generic;

namespace GRNVerificationSystem.Models
{
    public class DashboardMV
    {
        // Total Counts
        public int TotalUsers { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalBills { get; set; }
        public int TotalPackages { get; set; }
        public int TotalGRNs { get; set; }
        public int TotalVerifications { get; set; }

        // Active Counts
        public int ActiveUsers { get; set; }
        public int ActivePackages { get; set; }

        // Verification Status
        public int PendingVerifications { get; set; }
        public int CompletedVerifications { get; set; }
        public int ApprovedVerifications { get; set; }
        public int RejectedVerifications { get; set; }

        // ✅ Bill Status (ADD KARO)
        public int PendingBills { get; set; }
        public int CompletedBills { get; set; }
        public int ApprovedBills { get; set; }
        public int RejectedBills { get; set; }

        // ✅ Lists (ADD KARO)
        public List<LatestBill> LatestBills { get; set; }
        public List<LatestVerification> LatestVerifications { get; set; }
        public List<MonthlyVerification> MonthlyVerifications { get; set; }
    }

    // ✅ LatestBill Model
    public class LatestBill
    {
        public int Id { get; set; }
        public string BillNo { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalMeters { get; set; }
        public string Status { get; set; }
        public decimal Amount { get; set; }
    }

    // ✅ LatestVerification Model (ADD KARO)
    public class LatestVerification
    {
        public int Id { get; set; }
        public int GrnId { get; set; }
        public string VerificationMode { get; set; }
        public string Status { get; set; }
        public DateTime VerifiedDate { get; set; }
        public string VerifiedByName { get; set; }
    }

    // ✅ MonthlyVerification Model (ADD KARO)
    public class MonthlyVerification
    {
        public int Month { get; set; }
        public string MonthName { get; set; }
        public int Total { get; set; }
        public int Pending { get; set; }
        public int Completed { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
    }
}