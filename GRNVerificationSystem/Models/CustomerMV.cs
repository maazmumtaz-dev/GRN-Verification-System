using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class CustomerMV
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Customer Code is Required")]
        [Display(Name = "Customer Code")]
        [StringLength(20)]
        public string CustomerCode { get; set; }

        [Required(ErrorMessage = "Customer Name is Required")]
        [Display(Name = "Customer Name")]
        [StringLength(150)]
        public string CustomerName { get; set; }
      

        [Required(ErrorMessage = "Phone Number is Required")]
        [Display(Name = "Phone")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Display(Name = "Address")]
        [StringLength(250)]
        public string Address { get; set; }

        [Display(Name = "Status")]
        public bool? Status { get; set; }
    }
}