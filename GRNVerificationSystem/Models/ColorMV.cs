using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class ColorMV
    {

        public int ColorId { get; set; }



        [Required(ErrorMessage = "Color Name Required")]
        [Display(Name = "Color Name")]
        [StringLength(100)]
        public string ColorName { get; set; }



        [Display(Name = "Status")]
        public bool? Status { get; set; }


    }
}