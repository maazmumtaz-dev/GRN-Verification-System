using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GRNVerificationSystem.Models
{
    public class GRNMV
    {
        public int GrnId { get; set; }

        [Display(Name = "GRN No")]
        [Required]
        public string GrnNo { get; set; }

        [Display(Name = "Bill No")]
        public string BillNo { get; set; }

        [Display(Name = "Gate No")]
        public string GateNo { get; set; }

        [Display(Name = "Customer")]
        [Required]
        public int CustomerId { get; set; }

        [Display(Name = "Supplier")]
        public int? SupplierId { get; set; }

        [Display(Name = "Driver Name")]
        public string DriverName { get; set; }

        [Display(Name = "Driver Phone")]
        public string DriverPhone { get; set; }

        [Display(Name = "Vehicle No")]
        public string VehicleNo { get; set; }

        [Display(Name = "Total Meters")]
        public decimal? TotalMeters { get; set; }

        public DateTime? EntryDate { get; set; }

        public TimeSpan? EntryTime { get; set; }

        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        // Dropdowns
        public IEnumerable<SelectListItem> CustomerList { get; set; }

        public IEnumerable<SelectListItem> SupplierList { get; set; }

        public IEnumerable<SelectListItem> PackageTypeList { get; set; }

        public IEnumerable<SelectListItem> FabricList { get; set; }

        public IEnumerable<SelectListItem> ColorList { get; set; }

        public IEnumerable<SelectListItem> UnitList { get; set; }

        // Packages
        public List<GRNPackageMV> Packages { get; set; }

        public GRNMV()
        {
            Packages = new List<GRNPackageMV>();
        }
    }
}