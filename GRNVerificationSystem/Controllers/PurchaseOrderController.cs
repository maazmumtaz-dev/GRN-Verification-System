using DatabaseLayer;
using GRNVerificationSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace GRNVerificationSystem.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly GRN_Verification_DBEntities db =
            new GRN_Verification_DBEntities();


        // ================= INDEX =================
        public ActionResult Index()
        {
            try
            {
                var demands = db.ProductionDemandHeaders.ToList();

                List<PurchaseOrderListVM> list =
                    new List<PurchaseOrderListVM>();


                foreach (var demand in demands)
                {

                    var po = db.PurchaseOrderHeaders
                        .FirstOrDefault(x => x.DemandId == demand.DemandId);


                    var grn = demand.grn_master;


                    bool isApproved = false;
                    bool hasBill = false;
                    int? billId = null;


                    if (po != null)
                    {
                        isApproved =
                            db.PurchaseOrderApprovals
                            .Any(a => a.PurchaseOrderId == po.PurchaseOrderId
                            && a.ApprovalStatus == "Approved");


                        var bill = db.bill_master
                            .FirstOrDefault(b =>
                            b.SupplierId == po.SupplierId);


                        if (bill != null)
                        {
                            hasBill = true;
                            billId = bill.BillId;
                        }
                    }



                    list.Add(new PurchaseOrderListVM
                    {
                        DemandId = demand.DemandId,


                        PurchaseOrderId = po != null
                            ? po.PurchaseOrderId
                            : (int?)null,


                        PONumber = po != null
                            ? po.PONumber
                            : "Not Created",


                        GRNNo = grn != null
                            ? grn.GrnNo
                            : "N/A",


                        SupplierName =
                            grn?.supplier_master?.SupplierName
                            ?? "N/A",


                        CustomerName =
                            grn?.customer_master?.CustomerName
                            ?? "N/A",


                        TotalPackages =
                            grn != null
                            ? grn.grn_package.Count()
                            : 0,


                        TotalLength =
                            grn?.TotalMeters ?? 0,


                        DemandDate =
                            demand.DemandDate,


                        POStatus =
                            po != null
                            ? "Created"
                            : "Not Created",



                        ApprovalStatus =
                            po == null
                            ? ""
                            :
                            (
                                isApproved
                                ? "Approved"
                                : "Pending"
                            ),



                        IsApproved = isApproved,


                        HasBill = hasBill,


                        BillId = billId

                    });

                }


                return View(list);

            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "Unable to load Purchase Orders.";

                return View(new List<PurchaseOrderListVM>());
            }
        }
        // ================= CREATE GET =================

        public ActionResult Create(int demandId)
        {
            try
            {
                // Get Production Demand
                var demand = db.ProductionDemandHeaders
                    .FirstOrDefault(x => x.DemandId == demandId);


                if (demand == null)
                {
                    TempData["ErrorMessage"] =
                        "Production Demand not found.";

                    return RedirectToAction("Index");

                }


                // Duplicate PO Check
                bool exists = db.PurchaseOrderHeaders
                    .Any(x => x.DemandId == demandId);


                if (exists)
                {
                    TempData["ErrorMessage"] =
                        "Purchase Order already exists.";

                    return RedirectToAction("Index");
                }



                // Get GRN
                var grn = demand.grn_master;



                PurchaseOrderCreateVM model =
                    new PurchaseOrderCreateVM();


                model.DemandId = demand.DemandId;


                model.DemandDate = demand.DemandDate;



                if (grn != null)
                {

                    model.GRNNo = grn.GrnNo;

                    model.BillNo = grn.BillNo;


                    model.SupplierId =
                        grn.SupplierId ?? 0;


                    model.TotalPackages =
                        grn.grn_package.Count();


                    model.TotalLength =
                        grn.TotalMeters ?? 0;


                    model.SupplierName =
                        grn.supplier_master != null
                        ?
                        grn.supplier_master.SupplierName
                        :
                        "N/A";


                    model.CustomerName =
                        grn.customer_master != null
                        ?
                        grn.customer_master.CustomerName
                        :
                        "N/A";

                }
                else
                {

                    model.GRNNo = "N/A";

                    model.BillNo = "N/A";

                    model.SupplierId = 0;

                    model.TotalPackages = 0;

                    model.TotalLength = 0;

                    model.SupplierName = "N/A";

                    model.CustomerName = "N/A";

                }



                // Manual Entry
                model.PONumber = "";

                model.PODate = DateTime.Now;

                model.Status = "Pending";

                model.DeliveryDate = null;

                model.PaymentTerms = "";

                model.Remarks = "";



                return View(model);

            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "Error loading Purchase Order form.";

                return RedirectToAction("Index");
            }
        }
        // ======================== GET: PurchaseOrder/Details/{id} ========================

        // ======================== DETAILS ========================

        public ActionResult Details(int id)
        {
            try
            {
                var po = db.PurchaseOrderHeaders
                    .FirstOrDefault(x => x.PurchaseOrderId == id);


                if (po == null)
                {
                    TempData["ErrorMessage"] = "Purchase Order not found.";
                    return RedirectToAction("Index");
                }



                var demand = db.ProductionDemandHeaders
                    .FirstOrDefault(x => x.DemandId == po.DemandId);



                if (demand == null)
                {
                    TempData["ErrorMessage"] = "Production Demand not found.";
                    return RedirectToAction("Index");
                }



                var grn = demand.grn_master;



                PurchaseOrderDetailsVM model = new PurchaseOrderDetailsVM
                {

                    PurchaseOrderId = po.PurchaseOrderId,


                    PONumber = po.PONumber,


                    DemandId = demand.DemandId,


                    DemandDate = demand.DemandDate,



                    PODate = po.PODate.HasValue
                        ? po.PODate.Value
                        : DateTime.MinValue,



                    SupplierId = po.SupplierId.HasValue
                        ? po.SupplierId.Value
                        : 0,



                    SupplierName =
                        grn != null &&
                        grn.supplier_master != null
                        ?
                        grn.supplier_master.SupplierName
                        :
                        "N/A",



                    CustomerName =
                        grn != null &&
                        grn.customer_master != null
                        ?
                        grn.customer_master.CustomerName
                        :
                        "N/A",



                    GRNNo =
                        grn != null
                        ?
                        grn.GrnNo
                        :
                        "N/A",



                    BillNo =
                        grn != null
                        ?
                        grn.BillNo
                        :
                        "N/A",



                    TotalPackages =
                        grn != null
                        ?
                        grn.grn_package.Count()
                        :
                        0,



                    TotalLength =
                        grn != null &&
                        grn.TotalMeters.HasValue
                        ?
                        grn.TotalMeters.Value
                        :
                        0,



                    DeliveryDate = po.DeliveryDate,


                    PaymentTerms = po.PaymentTerms,


                    Remarks = po.Remarks,


                    Status = po.Status,



                    CreatedAt =
                        po.CreatedAt.HasValue
                        ?
                        po.CreatedAt.Value
                        :
                        DateTime.MinValue,



                    CreatedBy =
                        po.CreatedBy.HasValue
                        ?
                        po.CreatedBy.Value
                        :
                        0
                };



                return View(model);

            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "Error loading Purchase Order details.";

                return RedirectToAction("Index");
            }
        }




        // ======================== CREATE POST ========================


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PurchaseOrderCreateVM model)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return View(model);
                }



                bool exists = db.PurchaseOrderHeaders
                    .Any(x => x.DemandId == model.DemandId);



                if (exists)
                {
                    TempData["ErrorMessage"] =
                        "Purchase Order already exists.";

                    return RedirectToAction("Index");
                }



                PurchaseOrderHeader po =
                    new PurchaseOrderHeader
                    {

                        PONumber = model.PONumber,


                        DemandId = model.DemandId,


                        PODate = model.PODate,


                        SupplierId = model.SupplierId,


                        DeliveryDate = model.DeliveryDate,


                        PaymentTerms = model.PaymentTerms,


                        Remarks = model.Remarks,


                        Status = model.Status,



                        CreatedBy = GetCurrentUserId(),


                        CreatedAt = DateTime.Now
                    };



                db.PurchaseOrderHeaders.Add(po);


                db.SaveChanges();



                TempData["SuccessMessage"] =
                    "Purchase Order created successfully.";



                return RedirectToAction("Index");

            }
            catch (Exception)
            {

                TempData["ErrorMessage"] =
                    "Error saving Purchase Order.";


                return View(model);
            }
        }




        // ======================== CURRENT USER ========================


        private int GetCurrentUserId()
        {
            if (Session["UserId"] != null)
            {
                return Convert.ToInt32(Session["UserId"]);
            }


            return 1;
        }
    }
}
