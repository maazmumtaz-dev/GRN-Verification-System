using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRNVerificationSystem.Models
{
    public class PurchaseOrderListVM
    {
        public int DemandId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string ApprovalStatus { get; set; }

        public bool IsApproved { get; set; }

        public bool HasBill { get; set; }

        public int? BillId { get; set; }
        public string PONumber { get; set; }
        public string GRNNo { get; set; }
        public string SupplierName { get; set; }
        public string CustomerName { get; set; }
        public int TotalPackages { get; set; }
        public decimal TotalLength { get; set; }
        public DateTime DemandDate { get; set; }
        public string POStatus { get; set; } // "Created" or "Not Created"
        // No explicit Action property; the view will decide based on POStatus.
    }
}