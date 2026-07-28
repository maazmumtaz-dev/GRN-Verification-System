using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GRNVerificationSystem.Models
{
    public class VerificationItemMV
    {

        public int VerificationItemId { get; set; }



        public int? VerificationPackageId { get; set; }



        [Display(Name = "Fabric")]
        public int? FabricId { get; set; }



        [Display(Name = "Color")]
        public int? ColorId { get; set; }



        [Display(Name = "Length")]
        public decimal? Length { get; set; }



        [Display(Name = "Reject Length")]
        public decimal? RejectLength { get; set; }



        [Display(Name = "Defect")]
        public int? DefectId { get; set; }



        [Display(Name = "Item Status")]
        public string ItemStatus { get; set; }



        public DateTime? CreatedAt { get; set; }



        // Display Fields

        public string FabricName { get; set; }

        public string ColorName { get; set; }

        public string DefectName { get; set; }
        public string UnitName { get; set; }

        public int? ExpectedQuantity { get; set; }

        public decimal? ExpectedLength { get; set; }

        public decimal? ExpectedMeters { get; set; }



        // Dropdown Lists

        public IEnumerable<SelectListItem> FabricList { get; set; }


        public IEnumerable<SelectListItem> ColorList { get; set; }


        public IEnumerable<SelectListItem> DefectList { get; set; }
        public List<SelectListItem> PackageList { get; set; }


    }
}