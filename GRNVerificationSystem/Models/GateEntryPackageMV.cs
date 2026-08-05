using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class GateEntryPackageMV
    {

        public int Id { get; set; }


        [Display(Name = "Package Type")]
        public int? PackageTypeId { get; set; }


        [Display(Name = "Package Name")]
        public string PackageName { get; set; }



        [Display(Name = "Total Items")]
        public int? TotalItems { get; set; }



        [Display(Name = "Sequence No")]
        public int? SequenceNo { get; set; }



        [Display(Name = "Total Meters")]
        public decimal? TotalMeters { get; set; }



        // Package Items

        public List<GateEntryItemMV> Items { get; set; }



        public GateEntryPackageMV()
        {
            Items = new List<GateEntryItemMV>();
        }

    }
}