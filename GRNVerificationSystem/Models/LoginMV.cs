using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class LoginMV
    {

        [Required(ErrorMessage = "User Name Required")]
        [Display(Name = "User Name")]
        public string UserName { get; set; }



        [Required(ErrorMessage = "Email Required")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }



        [Required(ErrorMessage = "Password Required")]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }



        // Remember Me Option
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

    }
}