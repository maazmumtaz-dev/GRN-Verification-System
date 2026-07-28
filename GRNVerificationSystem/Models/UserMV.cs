using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GRNVerificationSystem.Models
{
    public class UserMV
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "User Name is Required")]
        [Display(Name = "User Name")]
        [StringLength(100)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "Please Select Role")]
        [Display(Name = "Role")]
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        [Display(Name = "Status")]
        public bool? Status { get; set; }

        public IEnumerable<SelectListItem> RoleList { get; set; }
    }
}