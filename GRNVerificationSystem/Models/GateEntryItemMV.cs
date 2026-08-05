using System.ComponentModel.DataAnnotations;

namespace GRNVerificationSystem.Models
{
    public class GateEntryItemMV
    {

        public int Id { get; set; }


        public int GateEntryId { get; set; }



        // Fabric

        [Display(Name = "Fabric")]
        public int? FabricId { get; set; }




        [Display(Name = "Product / Fabric")]
        [Required(ErrorMessage = "Product is required")]
        public int ProductId { get; set; }



        public string ProductName { get; set; }




        [Display(Name = "Colour")]
        public int? ColorId { get; set; }



        public string ColorName { get; set; }




        [Display(Name = "Unit")]
        public int? UnitId { get; set; }



        public string UnitName { get; set; }




        [Display(Name = "Quantity")]
        [Required(ErrorMessage = "Quantity is required")]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }




        [Display(Name = "Length")]
        public decimal? Length { get; set; }




        [Display(Name = "Total Meters")]
        public decimal? TotalMeters { get; set; }

    }
}