using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GRNVerificationSystem.Models
{
    public class VerificationHistoryMV
    {

        public int HistoryId { get; set; }



        public int VerificationItemId { get; set; }



        [Display(Name = "Old Length")]
        public decimal? OldLength { get; set; }



        [Display(Name = "New Length")]
        public decimal? NewLength { get; set; }




        [Display(Name = "Old Fabric")]
        public int? OldFabric { get; set; }




        [Display(Name = "New Fabric")]
        public int? NewFabric { get; set; }




        [Display(Name = "Old Color")]
        public int? OldColor { get; set; }




        [Display(Name = "New Color")]
        public int? NewColor { get; set; }




        public int? EditedBy { get; set; }



        public DateTime? EditedDate { get; set; }




        // Display Names

        public string ItemName { get; set; }

        public string OldFabricName { get; set; }

        public string NewFabricName { get; set; }

        public string OldColorName { get; set; }

        public string NewColorName { get; set; }



    }
}