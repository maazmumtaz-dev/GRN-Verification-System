using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class GRNPackageMV
    {
        public int PackageId { get; set; }

        public int GrnId { get; set; }

        [Display(Name = "Package Type")]
        public int PackageTypeId { get; set; }

        [Display(Name = "Package Name")]
        public string PackageName { get; set; }

        [Display(Name = "Total Items")]
        public int? TotalItems { get; set; }

        [Display(Name = "Total Meters")]
        public decimal? TotalMeters { get; set; }

        public int? SequenceNo { get; set; }

        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        // Multiple Items
        public List<GRNItemMV> Items { get; set; }

        public GRNPackageMV()
        {
            Items = new List<GRNItemMV>();
        }
    }
}