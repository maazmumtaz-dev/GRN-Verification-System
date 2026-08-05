using System.Collections.Generic;

namespace GRNVerificationSystem.Models
{
    public class GatePackageMV
    {
        public int Id { get; set; }

        public int PackageTypeId { get; set; }

        public string PackageName { get; set; }

        public int TotalItems { get; set; }

        public int SequenceNo { get; set; }

        public decimal TotalMeters { get; set; }

        public List<GateItemMV> Items { get; set; }

        public GatePackageMV()
        {
            Items = new List<GateItemMV>();
        }
    }
}