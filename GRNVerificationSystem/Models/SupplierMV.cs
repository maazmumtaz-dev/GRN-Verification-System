using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class SupplierMV
    {

        public int SupplierId { get; set; }



        [Required(ErrorMessage = "Supplier Name Required")]
        [Display(Name = "Supplier Name")]
        [StringLength(150)]
        public string SupplierName { get; set; }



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