using System;

namespace GRNVerificationSystem.Models
{
    public class PurchaseOrderApprovalVM
    {
        public int ApprovalId { get; set; }

        public int PurchaseOrderId { get; set; }

        public string PONumber { get; set; }

        public string GRNNo { get; set; }

        public string SupplierName { get; set; }

        public decimal TotalLength { get; set; }

        public DateTime PODate { get; set; }

        public string ApprovalStatus { get; set; }

        public string ApprovalRemarks { get; set; }

        public int? ApprovedBy { get; set; }

        public DateTime? ApprovalDate { get; set; }
    }
}