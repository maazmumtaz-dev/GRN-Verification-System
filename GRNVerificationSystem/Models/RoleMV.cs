using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class RoleMV
    {
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role Name is Required")]
        [Display(Name = "Role Name")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters allowed")]
        public string RoleName { get; set; }

        [Display(Name = "Status")]
        public bool? Status { get; set; }
    }
}