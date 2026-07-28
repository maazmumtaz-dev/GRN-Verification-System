using System;

namespace GRNVerificationSystem.Models
{
    public class ReportMV
    {
        public int GrnId { get; set; }

        public string GrnNo { get; set; }

        public string BillNo { get; set; }

        public string GateNo { get; set; }

        public string CustomerName { get; set; }

        public DateTime? EntryDate { get; set; }

        public decimal? TotalMeters { get; set; }

        public string Status { get; set; }

        // Search & Filters

        public string SearchText { get; set; }

        public int? CustomerId { get; set; }

        public string FilterStatus { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}