using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRNVerificationSystem.Models
{
    public class PurchaseOrderDetailsVM
    {
        public int PurchaseOrderId { get; set; }
        public string PONumber { get; set; }
        public int DemandId { get; set; }
        public DateTime DemandDate { get; set; }
        public DateTime PODate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string CustomerName { get; set; }
        public string GRNNo { get; set; }
        public string BillNo { get; set; }
        public int TotalPackages { get; set; }
        public decimal TotalLength { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string PaymentTerms { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
    }
}
