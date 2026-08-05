using System;

namespace GRNVerificationSystem.Models
{
    public class ProductionDemandListVM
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

        public DateTime VerificationDate { get; set; }

        public int VerifiedBy { get; set; }


        // Production Demand
        public bool HasDemand { get; set; }

        public int? DemandId { get; set; }

        public string DemandStatus { get; set; }



        // Purchase Order
        public bool HasPurchaseOrder { get; set; }

        public int? PurchaseOrderId { get; set; }

    }
}