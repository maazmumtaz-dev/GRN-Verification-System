using System;
using System.Collections.Generic;

namespace GRNVerificationSystem.Models
{
    public class VerificationPackageMV
    {

        public int VerificationPackageId { get; set; }



        public int? VerificationId { get; set; }



        public int? PackageId { get; set; }



        public int? VerifiedItems { get; set; }



        public decimal? VerifiedMeters { get; set; }



        public string PackageStatus { get; set; }



        // Display Names

        public string PackageName { get; set; }
        public string PackageTypeName { get; set; }

        public int? ExpectedItems { get; set; }

        public decimal? ExpectedMeters { get; set; }



        public string VerificationMode { get; set; }



        // Child Items

        public List<VerificationItemMV> Items { get; set; }


    }
}