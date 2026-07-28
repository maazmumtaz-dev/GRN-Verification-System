using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class UnitMV
    {

        public int UnitId { get; set; }



        [Required(ErrorMessage = "Unit Name Required")]
        [Display(Name = "Unit Name")]
        [StringLength(50)]
        public string UnitName { get; set; }

    }
}