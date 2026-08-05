using System;

namespace GRNVerificationSystem.Models
{
    public class GateEntryListMV
    {
        public int Id { get; set; }
        public int GrnId { get; set; }
        public string GateEntryNo { get; set; }
        public DateTime? EntryDate { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public decimal TotalQuantity { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}