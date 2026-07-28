using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class PackageTypeMV
    {

        public int PackageTypeId { get; set; }



        [Required(ErrorMessage = "Package Type Name Required")]
        [Display(Name = "Package Type Name")]
        [StringLength(100)]
        public string PackageTypeName { get; set; }



        [Display(Name = "Status")]
        public bool? Status { get; set; }


    }
}