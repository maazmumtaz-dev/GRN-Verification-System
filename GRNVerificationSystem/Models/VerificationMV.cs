using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GRNVerificationSystem.Models
{
    public class VerificationMV
    {

        public int VerificationId { get; set; }


        [Required(ErrorMessage = "GRN Required")]
        [Display(Name = "GRN")]
        public int GrnId { get; set; }
        public string GrnNo { get; set; }

        public string BillNo { get; set; }

        public string GateNo { get; set; }

        public string CustomerName { get; set; }

        public string SupplierName { get; set; }

        public decimal? TotalMeters { get; set; }




        [Required(ErrorMessage = "Verification Mode Required")]
        [Display(Name = "Verification Mode")]
        public string VerificationMode { get; set; }



        public int? VerifiedBy { get; set; }


        public DateTime? VerifiedDate { get; set; }



        public string Status { get; set; }



        // Dropdown

        public IEnumerable<SelectListItem> GRNList { get; set; }



        public List<VerificationPackageMV> Packages { get; set; }

    }
}