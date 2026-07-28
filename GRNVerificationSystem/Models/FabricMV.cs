using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class FabricMV
    {

        public int FabricId { get; set; }



        [Required(ErrorMessage = "Fabric Code Required")]
        [Display(Name = "Fabric Code")]
        [StringLength(50)]
        public string FabricCode { get; set; }



        [Required(ErrorMessage = "Fabric Name Required")]
        [Display(Name = "Fabric Name")]
        [StringLength(150)]
        public string FabricName { get; set; }



        [Display(Name = "Status")]
        public bool? Status { get; set; }


    }
}