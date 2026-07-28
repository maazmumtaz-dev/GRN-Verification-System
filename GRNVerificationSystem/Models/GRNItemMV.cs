using System;
using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class GRNItemMV
    {
        public int ItemId { get; set; }

        public int PackageId { get; set; }

        [Display(Name = "Fabric")]
        public int? FabricId { get; set; }

        [Display(Name = "Color")]
        public int? ColorId { get; set; }

        [Display(Name = "Unit")]
        public int? UnitId { get; set; }

        [Display(Name = "Quantity")]
        public int? Quantity { get; set; }

        [Display(Name = "Length")]
        public decimal? Length { get; set; }

        [Display(Name = "Total Meters")]
        public decimal? TotalMeters { get; set; }

        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}