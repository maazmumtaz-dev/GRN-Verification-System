using System;

namespace GRNVerificationSystem.Models
{
    public class PendingGateEntryMV
    {
        public int GrnId { get; set; }
        public int GateEntryId { get; set; }
        public string GrnNo { get; set; }
        public string BillNo { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public string GateNo { get; set; }
        public int TotalPackages { get; set; }
        public decimal TotalLength { get; set; }
        public DateTime EntryDate { get; set; }
        public string Status { get; set; }
        public bool HasDemand { get; set; }

        public int? DemandId { get; set; }
    }
}