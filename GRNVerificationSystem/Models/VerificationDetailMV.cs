using System;
using System.Collections.Generic;

namespace GRNVerificationSystem.Models
{
    public class VerificationDetailMV
    {
        public int VerificationId { get; set; }
        public int GrnId { get; set; }
        public string GrnNo { get; set; }
        public string BillNo { get; set; }
        public string GateNo { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public string DriverName { get; set; }
        public string VehicleNo { get; set; }
        public int TotalPackages { get; set; }
        public decimal TotalLength { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime VerifiedDate { get; set; }
        public int VerifiedBy { get; set; }
        public string VerificationMode { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }

        public List<VerificationPackageMV> Packages { get; set; }
    }
}