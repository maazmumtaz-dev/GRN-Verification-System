using DatabaseLayer;
using GRNVerificationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class PurchaseApprovalController : Controller
    {
        private GRN_Verification_DBEntities db =
            new GRN_Verification_DBEntities();


        public ActionResult Index()
        {

            var list = db.PurchaseOrderHeaders
                .Where(x =>
                !db.PurchaseOrderApprovals
                .Any(a => a.PurchaseOrderId == x.PurchaseOrderId
                && a.ApprovalStatus == "Approved"))
                .Select(x => new PurchaseOrderApprovalVM
                {

                    PurchaseOrderId = x.PurchaseOrderId,

                    PONumber = x.PONumber,

                    PODate = x.PODate ?? DateTime.Now,

                    GRNNo = x.ProductionDemandHeader
                           .grn_master.GrnNo,

                    SupplierName =
                    x.ProductionDemandHeader
                    .grn_master
                    .supplier_master.SupplierName,


                    TotalLength =
                    x.ProductionDemandHeader
                    .grn_master.TotalMeters ?? 0,


                    ApprovalStatus = "Pending"

                })
                .ToList();


            return View(list);
        }


        public ActionResult Approve(int id)
        {
            var po = db.PurchaseOrderHeaders
                .FirstOrDefault(x => x.PurchaseOrderId == id);


            if (po == null)
            {
                return HttpNotFound();
            }



            // ==========================
            // SAVE APPROVAL
            // ==========================

            var approval = new PurchaseOrderApproval
            {
                PurchaseOrderId = id,

                ApprovalStatus = "Approved",

                ApprovedBy = Convert.ToInt32(Session["UserId"] ?? 1),

                ApprovalDate = DateTime.Now,

                CreatedDate = DateTime.Now
            };


            db.PurchaseOrderApprovals.Add(approval);



            // ==========================
            // AUTO CREATE BILL
            // ==========================

            var grn = po.ProductionDemandHeader.grn_master;


            if (grn != null)
            {

                bool billExist = db.bill_master
                    .Any(x => x.BillNo == "BILL-" + po.PONumber);



                if (!billExist)
                {

                    bill_master bill = new bill_master
                    {
                        BillNo = "BILL-" + po.PONumber,

                        CustomerId = grn.CustomerId,

                        SupplierId = grn.SupplierId,

                        BillDate = DateTime.Now,

                        TotalPackages = grn.grn_package.Count(),

                        TotalMeters = grn.TotalMeters,

                        Status = "Pending",

                        CreatedAt = DateTime.Now
                    };


                    db.bill_master.Add(bill);

                }

            }



            db.SaveChanges();



            TempData["SuccessMessage"] =
                "Purchase Order Approved & Bill Created Successfully";


            return RedirectToAction("Index", "PurchaseOrder");
        }


        public ActionResult Reject(int id)
        {
            var approval = new PurchaseOrderApproval
            {
                PurchaseOrderId = id,

                ApprovalStatus = "Rejected",

                ApprovedBy = Convert.ToInt32(Session["UserId"] ?? 1),

                ApprovalDate = DateTime.Now,

                CreatedDate = DateTime.Now
            };


            db.PurchaseOrderApprovals.Add(approval);

            db.SaveChanges();


            TempData["SuccessMessage"] =
                "Purchase Order Rejected Successfully";


            return RedirectToAction("Index", "PurchaseOrder");
        }
    }
}
