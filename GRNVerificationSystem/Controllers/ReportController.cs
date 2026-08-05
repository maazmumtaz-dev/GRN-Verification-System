using Rotativa;
using OfficeOpenXml;
using System.IO;
using DatabaseLayer;
using GRNVerificationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class ReportController : Controller
    {
        private GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        //=====================================
        // REPORT DASHBOARD
        //=====================================
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GateEntryReport(string searchText, DateTime? fromDate, DateTime? toDate)
        {
            var data = db.gate_entry_master.ToList();


            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.GateEntryNo.Contains(searchText)
                ).ToList();
            }


            if (fromDate.HasValue)
            {
                data = data.Where(x =>
                    x.EntryDate >= fromDate.Value
                ).ToList();
            }


            if (toDate.HasValue)
            {
                data = data.Where(x =>
                    x.EntryDate <= toDate.Value
                ).ToList();
            }


            return View(data);
        }
        public ActionResult GateEntryExcel(string searchText = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Maaz Mumtaz");

            var data = db.gate_entry_master
                .Select(x => new
                {
                    GateNo = x.GateEntryNo,
                    GrnNo = x.grn_master.Select(g => g.GrnNo).FirstOrDefault(),
                    x.EntryDate,
                    Supplier = x.supplier_master != null ? x.supplier_master.SupplierName : "",
                    x.Status
                })
                .ToList();

            // Apply filters if provided
            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.GateNo.Contains(searchText) || x.GrnNo.Contains(searchText)).ToList();
            }
            if (fromDate.HasValue)
            {
                data = data.Where(x => x.EntryDate >= fromDate).ToList();
            }
            if (toDate.HasValue)
            {
                data = data.Where(x => x.EntryDate <= toDate).ToList();
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Gate Entry Report");

                // Headers
                sheet.Cells[1, 1].Value = "Gate No";
                sheet.Cells[1, 2].Value = "GRN No";
                sheet.Cells[1, 3].Value = "Entry Date";
                sheet.Cells[1, 4].Value = "Supplier";
                sheet.Cells[1, 5].Value = "Status";

                int row = 2;
                foreach (var item in data)
                {
                    sheet.Cells[row, 1].Value = item.GateNo;
                    sheet.Cells[row, 2].Value = item.GrnNo;
                    sheet.Cells[row, 3].Value = item.EntryDate;
                    sheet.Cells[row, 4].Value = item.Supplier;
                    sheet.Cells[row, 5].Value = item.Status;
                    row++;
                }

                sheet.Cells.AutoFitColumns();

                byte[] file = package.GetAsByteArray();
                return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "GateEntryReport.xlsx");
            }
        }

        public ActionResult GateEntryPrint(string searchText = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Reuse the same query logic as the report action
            var data = db.gate_entry_master
                .Select(x => new
                {
                    x.Id,
                    GateNo = x.GateEntryNo,
                    GrnNo = x.grn_master.Select(g => g.GrnNo).FirstOrDefault(),
                    x.EntryDate,
                    x.Status,
                    Supplier = x.supplier_master != null ? x.supplier_master.SupplierName : ""
                })
                .ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.GateNo.Contains(searchText) || x.GrnNo.Contains(searchText)).ToList();
            }
            if (fromDate.HasValue)
            {
                data = data.Where(x => x.EntryDate >= fromDate).ToList();
            }
            if (toDate.HasValue)
            {
                data = data.Where(x => x.EntryDate <= toDate).ToList();
            }

            ViewBag.PrintMode = true;
            return View("GateEntryReport", data);
        }

        //=====================================
        // VERIFICATION REPORT
        //=====================================
        public ActionResult VerificationReport(string searchText)
        {
            var data = db.verification_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.grn_master != null && x.grn_master.GrnNo.Contains(searchText)).ToList();
            }

            return View(data);
        }

        public ActionResult VerificationExcel(string searchText = null)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Maaz Mumtaz");

            var data = db.verification_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.grn_master != null && x.grn_master.GrnNo.Contains(searchText)).ToList();
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Verification Report");

                // Headers
                sheet.Cells[1, 1].Value = "ID";
                sheet.Cells[1, 2].Value = "GRN No";
                sheet.Cells[1, 3].Value = "Verification Date";
                sheet.Cells[1, 4].Value = "Status";

                int row = 2;
                foreach (var item in data)
                {
                    sheet.Cells[row, 1].Value = item.VerificationId;
                    sheet.Cells[row, 2].Value = item.grn_master?.GrnNo ?? "";
                    sheet.Cells[row, 3].Value = item.VerifiedDate;
                    sheet.Cells[row, 4].Value = item.Status;
                    row++;
                }

                sheet.Cells.AutoFitColumns();

                byte[] file = package.GetAsByteArray();
                return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "VerificationReport.xlsx");
            }
        }

        public ActionResult VerificationPrint(string searchText = null)
        {
            var data = db.verification_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.grn_master != null && x.grn_master.GrnNo.Contains(searchText)).ToList();
            }

            ViewBag.PrintMode = true;
            return View("VerificationReport", data);
        }

        //=====================================
        // PRODUCTION DEMAND REPORT
        //=====================================
        public ActionResult ProductionDemandReport(string searchText)
        {
            var data = db.ProductionDemandHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.DemandNo.Contains(searchText)).ToList();
            }

            return View(data);
        }

        public ActionResult ProductionDemandExcel(string searchText = null)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Maaz Mumtaz");

            var data = db.ProductionDemandHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.DemandNo.Contains(searchText)).ToList();
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Production Demand Report");

                // Headers (adjust according to actual entity properties)
                sheet.Cells[1, 1].Value = "ID";
                sheet.Cells[1, 2].Value = "Demand No";
                sheet.Cells[1, 3].Value = "Date";
                sheet.Cells[1, 4].Value = "Status";

                int row = 2;
                foreach (var item in data)
                {
                    sheet.Cells[row, 1].Value = item.DemandId;
                    sheet.Cells[row, 2].Value = item.DemandNo;
                    sheet.Cells[row, 3].Value = item.DemandDate;
                    sheet.Cells[row, 4].Value = item.Department;
                    sheet.Cells[row, 5].Value = item.Status;

                    row++;
                }

                sheet.Cells.AutoFitColumns();

                byte[] file = package.GetAsByteArray();
                return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ProductionDemandReport.xlsx");
            }
        }

        public ActionResult ProductionDemandPrint(string searchText = null)
        {
            var data = db.ProductionDemandHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.DemandNo.Contains(searchText)).ToList();
            }

            ViewBag.PrintMode = true;
            return View("ProductionDemandReport", data);
        }

        //=====================================
        // PURCHASE ORDER REPORT
        //=====================================
        public ActionResult PurchaseOrderReport(string searchText)
        {
            var data = db.PurchaseOrderHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.PONumber.Contains(searchText)).ToList();
            }

            return View(data);
        }

        public ActionResult PurchaseOrderExcel(string searchText = null)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Maaz Mumtaz");

            var data = db.PurchaseOrderHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.PONumber.Contains(searchText)).ToList();
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Purchase Order Report");

                // Headers
                sheet.Cells[1, 1].Value = "ID";
                sheet.Cells[1, 2].Value = "PO Number";
                sheet.Cells[1, 3].Value = "Date";
                sheet.Cells[1, 4].Value = "Supplier";
                sheet.Cells[1, 5].Value = "Status";

                int row = 2;
                foreach (var item in data)
                {
                    sheet.Cells[row, 1].Value = item.PurchaseOrderId;
                    sheet.Cells[row, 2].Value = item.PONumber;
                    sheet.Cells[row, 3].Value = item.PODate;
                    sheet.Cells[row, 4].Value = item.DeliveryDate;
                    sheet.Cells[row, 5].Value = item.SupplierId;
                    sheet.Cells[row, 6].Value = item.PaymentTerms;
                    sheet.Cells[row, 7].Value = item.Status;

                    row++;
                }
                sheet.Cells.AutoFitColumns();

                byte[] file = package.GetAsByteArray();
                return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PurchaseOrderReport.xlsx");
            }
        }

        public ActionResult PurchaseOrderPrint(string searchText = null)
        {
            var data = db.PurchaseOrderHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.PONumber.Contains(searchText)).ToList();
            }

            ViewBag.PrintMode = true;
            return View("PurchaseOrderReport", data);
        }

        //=====================================
        // BILL REPORT
        //=====================================
        public ActionResult BillReport(string searchText)
        {
            var data = db.bill_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.BillNo.Contains(searchText)).ToList();
            }

            return View(data);
        }

        public ActionResult BillExcel(string searchText = null)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Maaz Mumtaz");

            var data = db.bill_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.BillNo.Contains(searchText)).ToList();
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Bill Report");

                // Headers
                sheet.Cells[1, 1].Value = "ID";
                sheet.Cells[1, 2].Value = "Bill No";
                sheet.Cells[1, 3].Value = "Date";
                sheet.Cells[1, 4].Value = "Amount";
                sheet.Cells[1, 5].Value = "Status";

                int row = 2;
                foreach (var item in data)
                {
                    sheet.Cells[row, 1].Value = item.BillId;
                    sheet.Cells[row, 2].Value = item.BillNo;
                    sheet.Cells[row, 3].Value = item.BillDate;
                    sheet.Cells[row, 4].Value = item.TotalMeters;
                    sheet.Cells[row, 5].Value = item.Status;

                    row++;
                }

                sheet.Cells.AutoFitColumns();

                byte[] file = package.GetAsByteArray();
                return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BillReport.xlsx");
            }
        }

        public ActionResult BillPrint(string searchText = null)
        {
            var data = db.bill_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.BillNo.Contains(searchText)).ToList();
            }

            ViewBag.PrintMode = true;
            return View("BillReport", data);
        }

        //=====================================
        // PAYMENT REPORT
        //=====================================
        public ActionResult PaymentReport(string searchText)
        {
            var data = db.payment_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.PaymentNo.Contains(searchText)).ToList();
            }

            return View(data);
        }

        public ActionResult PaymentExcel(string searchText = null)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Maaz Mumtaz");

            var data = db.payment_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.PaymentNo.Contains(searchText)).ToList();
            }

            using (ExcelPackage package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Payment Report");

                // Headers
                sheet.Cells[1, 1].Value = "ID";
                sheet.Cells[1, 2].Value = "Payment No";
                sheet.Cells[1, 3].Value = "Date";
                sheet.Cells[1, 4].Value = "Amount";
                sheet.Cells[1, 5].Value = "Status";

                int row = 2;
                foreach (var item in data)
                {
                    sheet.Cells[row, 1].Value = item.PaymentId;
                    sheet.Cells[row, 2].Value = item.PaymentNo;
                    sheet.Cells[row, 3].Value = item.PaymentDate;
                    sheet.Cells[row, 4].Value = item.PaymentAmount;
                    sheet.Cells[row, 5].Value = item.Status;

                    row++;
                }

                sheet.Cells.AutoFitColumns();

                byte[] file = package.GetAsByteArray();
                return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PaymentReport.xlsx");
            }
        }

        public ActionResult PaymentPrint(string searchText = null)
        {
            var data = db.payment_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x => x.PaymentNo.Contains(searchText)).ToList();
            }

            ViewBag.PrintMode = true;
            return View("PaymentReport", data);
        }

        //=====================================
        // USER REPORT
        //=====================================
        public ActionResult UserReport()
        {
            var data = db.users.ToList();
            return View(data);
        }

        public ActionResult UserExcel()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Maaz Mumtaz");

            var data = db.users.ToList();

            using (ExcelPackage package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("User Report");

                // Headers
                sheet.Cells[1, 1].Value = "ID";
                sheet.Cells[1, 2].Value = "Username";
                sheet.Cells[1, 3].Value = "Email";
                sheet.Cells[1, 4].Value = "Full Name";
                sheet.Cells[1, 5].Value = "Role";

                int row = 2;
                foreach (var item in data)
                {
                    sheet.Cells[row, 1].Value = item.UserId;
                    sheet.Cells[row, 2].Value = item.UserName;
                    sheet.Cells[row, 3].Value = item.Email;
                    sheet.Cells[row, 4].Value = item.role != null ? item.role.RoleName : "";
                    sheet.Cells[row, 5].Value = item.role != null ? item.role.RoleName : "";
                    row++;
                }

                sheet.Cells.AutoFitColumns();

                byte[] file = package.GetAsByteArray();
                return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "UserReport.xlsx");
            }
        }

        public ActionResult UserPrint()
        {
            var data = db.users.ToList();
            ViewBag.PrintMode = true;
            return View("UserReport", data);
        }
        //=====================================
        // GATE ENTRY PDF
        //=====================================
        public ActionResult GateEntryPDF(string searchText = null)
        {
            var data = db.gate_entry_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.GateEntryNo.Contains(searchText))
                    .ToList();
            }

            return new ViewAsPdf("GateEntryReport", data)
            {
                FileName = "GateEntryReport.pdf"
            };
        }



        //=====================================
        // VERIFICATION PDF
        //=====================================
        public ActionResult VerificationPDF(string searchText = null)
        {
            var data = db.verification_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.grn_master != null &&
                    x.grn_master.GrnNo.Contains(searchText))
                    .ToList();
            }

            return new ViewAsPdf("VerificationReport", data)
            {
                FileName = "VerificationReport.pdf"
            };
        }



        //=====================================
        // PRODUCTION DEMAND PDF
        //=====================================
        public ActionResult ProductionDemandPDF(string searchText = null)
        {
            var data = db.ProductionDemandHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.DemandNo.Contains(searchText))
                    .ToList();
            }

            return new ViewAsPdf("ProductionDemandReport", data)
            {
                FileName = "ProductionDemandReport.pdf"
            };
        }



        //=====================================
        // PURCHASE ORDER PDF
        //=====================================
        public ActionResult PurchaseOrderPDF(string searchText = null)
        {
            var data = db.PurchaseOrderHeaders.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.PONumber.Contains(searchText))
                    .ToList();
            }

            return new ViewAsPdf("PurchaseOrderReport", data)
            {
                FileName = "PurchaseOrderReport.pdf"
            };
        }



        //=====================================
        // BILL PDF
        //=====================================
        public ActionResult BillPDF(string searchText = null)
        {
            var data = db.bill_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.BillNo.Contains(searchText))
                    .ToList();
            }

            return new ViewAsPdf("BillReport", data)
            {
                FileName = "BillReport.pdf"
            };
        }



        //=====================================
        // PAYMENT PDF
        //=====================================
        public ActionResult PaymentPDF(string searchText = null)
        {
            var data = db.payment_master.ToList();

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.PaymentNo.Contains(searchText))
                    .ToList();
            }

            return new ViewAsPdf("PaymentReport", data)
            {
                FileName = "PaymentReport.pdf"
            };
        }



        //=====================================
        // USER PDF
        //=====================================
        public ActionResult UserPDF()
        {
            var data = db.users.ToList();

            return new ViewAsPdf("UserReport", data)
            {
                FileName = "UserReport.pdf"
            };
        }
    }
}