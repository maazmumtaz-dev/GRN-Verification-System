using System;

namespace GRNVerificationSystem.Models
{
    public class DashboardMV
    {
        // ===========================================
        // 📊 STATISTICS CARDS
        // ===========================================

        // Card 1: Customers
        public int TotalCustomers { get; set; }
        public string CustomersDescription { get; set; }

        // Card 2: Bills
        public int TotalBills { get; set; }
        public string BillsDescription { get; set; }

        // Card 3: Verifications
        public int TotalVerifications { get; set; }
        public string VerificationsDescription { get; set; }

        // Card 4: Gate Entries
        public int TotalGateEntries { get; set; }
        public string GateEntriesDescription { get; set; }
    }
}