using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class ForgotPasswordMV
    {

        //==========================
        // EMAIL
        //==========================

        [Required(ErrorMessage = "Email Required")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }



        //==========================
        // NEW PASSWORD
        //==========================

        [Required(ErrorMessage = "New Password Required")]
        [Display(Name = "New Password")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }



        //==========================
        // CONFIRM PASSWORD
        //==========================

        [Required(ErrorMessage = "Confirm Password Required")]
        [Display(Name = "Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Password not matched")]
        public string ConfirmPassword { get; set; }

    }
}