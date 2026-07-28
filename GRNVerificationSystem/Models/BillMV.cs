using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GRNVerificationSystem.Models
{
    public class BillMV
    {
        public int BillId { get; set; }

        [Required]
        [Display(Name = "Bill No")]
        public string BillNo { get; set; }

        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Display(Name = "Supplier")]
        public int? SupplierId { get; set; }

        [Required]
        [Display(Name = "Bill Date")]
        public DateTime? BillDate { get; set; }

        [Display(Name = "Total Packages")]
        public int? TotalPackages { get; set; }

        [Display(Name = "Total Items")]
        public int? TotalItems { get; set; }

        [Display(Name = "Total Meters")]
        public decimal? TotalMeters { get; set; }

        [Required]
        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        // Navigation Names
        public string CustomerName { get; set; }

        public string SupplierName { get; set; }

        // Dropdown Lists
        public List<SelectListItem> CustomerList { get; set; }

        public List<SelectListItem> SupplierList { get; set; }

        public List<SelectListItem> StatusList { get; set; }

        public BillMV()
        {
            CustomerList = new List<SelectListItem>();
            SupplierList = new List<SelectListItem>();

            StatusList = new List<SelectListItem>()
            {
                new SelectListItem{ Text="Pending", Value="Pending"},
                new SelectListItem{ Text="Completed", Value="Completed"}
            };
        }
    }
}