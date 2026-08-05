using System;
using System.Collections.Generic;
using System.Web.Mvc;   // Required for SelectListItem

namespace GRNVerificationSystem.Models
{
    // ============================================
    // 1. VERIFICATION MASTER VIEW MODEL
    // ============================================
    public class VerificationMV
    {
        public int VerificationId { get; set; }
        public int GrnId { get; set; }
        public string GrnNo { get; set; }
        public string BillNo { get; set; }
        public string GateNo { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public decimal? TotalMeters { get; set; }
        public string VerificationMode { get; set; }
        public int? VerifiedBy { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string Status { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string Remarks { get; set; }

        // Dropdown list for GRN
        public IEnumerable<SelectListItem> GRNList { get; set; }

        // List of packages
        public List<VerificationPackageMV> Packages { get; set; }
    }

    // ============================================
    // 2. VERIFICATION PACKAGE VIEW MODEL
    // ============================================
    public class VerificationPackageMV
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int ExpectedItems { get; set; }
        public decimal? ExpectedMeters { get; set; }
        public string PackageStatus { get; set; }
        public List<VerificationItemMV> Items { get; set; }
    }

    // ============================================
    // 3. VERIFICATION ITEM VIEW MODEL
    // ============================================
    public class VerificationItemMV
    {
        public int? FabricId { get; set; }
        public int? ColorId { get; set; }
        public decimal ExpectedQuantity { get; set; }
        public decimal ExpectedLength { get; set; }
        public decimal ExpectedMeters { get; set; }
        public string FabricName { get; set; }
        public string ColorName { get; set; }
        public string UnitName { get; set; }

    }
}