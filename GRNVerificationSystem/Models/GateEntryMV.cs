using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GRNVerificationSystem.Models
{
    public class GateEntryMV
    {

        public GateEntryMV()
        {
            Packages = new List<GateEntryPackageMV>();
            Items = new List<GateEntryItemMV>();
            SessionItems = new List<SessionItemMV>();

            CustomerList = new List<SelectListItem>();
            SupplierList = new List<SelectListItem>();
            ProductList = new List<SelectListItem>();
            PackageTypeList = new List<SelectListItem>();
            FabricList = new List<SelectListItem>();
            ColorList = new List<SelectListItem>();
            UnitList = new List<SelectListItem>();
        }



        public int Id { get; set; }


        //============================
        // GATE INFORMATION
        //============================

        [Display(Name = "GRN No")]
        public string GrnNo { get; set; }


        [Display(Name = "Gate Entry No")]
        public string GateEntryNo { get; set; }


        [Display(Name = "Entry Date & Time")]
        public DateTime? EntryDateTime { get; set; }


        public string BillNo { get; set; }


        public string GateNo { get; set; }



        //============================
        // CUSTOMER SUPPLIER
        //============================

        [Display(Name = "Customer")]
        [Required(ErrorMessage = "Customer is required")]
        public int? CustomerId { get; set; }


        public string CustomerName { get; set; }



        [Display(Name = "Supplier")]
        public int? SupplierId { get; set; }


        public string SupplierName { get; set; }




        //============================
        // DRIVER VEHICLE
        //============================

        public string DriverName { get; set; }


        public string DriverPhone { get; set; }


        public string VehicleNo { get; set; }





        //============================
        // OLD FIELDS
        //============================

        public string GatePassNo { get; set; }


        public string BillNumber { get; set; }




        [Display(Name = "Total Quantity")]
        public decimal TotalQuantity { get; set; }




        [Display(Name = "Total Meters")]
        public decimal? TotalMeters { get; set; }




        public string VehicleNumber { get; set; }


        public string Remarks { get; set; }


        public string Status { get; set; }





        //============================
        // PACKAGE COLLECTION
        //============================

        public List<GateEntryPackageMV> Packages { get; set; }




        //============================
        // ITEM COLLECTION
        //============================

        public List<GateEntryItemMV> Items { get; set; }


        public List<SessionItemMV> SessionItems { get; set; }





        //============================
        // DROPDOWNS
        //============================

        public List<SelectListItem> CustomerList { get; set; }


        public List<SelectListItem> SupplierList { get; set; }


        public List<SelectListItem> ProductList { get; set; }


        public List<SelectListItem> PackageTypeList { get; set; }


        public List<SelectListItem> FabricList { get; set; }


        public List<SelectListItem> ColorList { get; set; }


        public List<SelectListItem> UnitList { get; set; }

    }
}