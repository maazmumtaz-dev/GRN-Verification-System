using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class ProductionDemandCreateVM
    {
        // Auto-loaded from verified GRN
        public int GrnId { get; set; }
        public int GateEntryId { get; set; }
        public string GrnNo { get; set; }
        public string BillNo { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public string GateNo { get; set; }
        public int TotalPackages { get; set; }
        public decimal TotalLength { get; set; }

        // User enters these
        [Required]
        public string Priority { get; set; }               // e.g. High/Medium/Low

        [Required]
        [DataType(DataType.Date)]
        public DateTime? RequiredDeliveryDate { get; set; }

        public string ProductionType { get; set; }
        public string Department { get; set; }
        public string Remarks { get; set; }

        // Package details (read-only from Gate Entry)
        public List<ProductionDemandPackageVM> Packages { get; set; }
    }

    public class ProductionDemandPackageVM
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public string Fabric { get; set; }          // Fabric Name
        public string Color { get; set; }           // Color Name
        public string PackageType { get; set; }
        public int PackageCount { get; set; }       // Total Items in package
        public decimal TotalLength { get; set; }    // Total Meters
        public string Unit { get; set; }
    }
}