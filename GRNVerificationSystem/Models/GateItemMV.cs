namespace GRNVerificationSystem.Models
{
    public class GateItemMV
    {
        public int FabricId { get; set; }

        public int? ColorId { get; set; }

        public int? UnitId { get; set; }

        public decimal Quantity { get; set; }

        public decimal Length { get; set; }

        public decimal TotalMeters { get; set; }
    }
}