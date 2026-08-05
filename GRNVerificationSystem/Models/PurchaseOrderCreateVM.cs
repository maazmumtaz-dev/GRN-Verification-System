using System;

namespace GRNVerificationSystem.Models
{
    public class PurchaseOrderCreateVM
    {
        // Demand & GRN read-only info
        public int DemandId { get; set; }

        public DateTime DemandDate { get; set; }

        public string GRNNo { get; set; }

        public string BillNo { get; set; }

        public int SupplierId { get; set; }

        public string SupplierName { get; set; }

        public string CustomerName { get; set; }

        public int TotalPackages { get; set; }

        public decimal TotalLength { get; set; }


        // PO editable fields
        public string PONumber { get; set; }

        public DateTime PODate { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string PaymentTerms { get; set; }

        public string Remarks { get; set; }

        public string Status { get; set; }


        // CreatedBy and CreatedAt are set server-side
    }
}
