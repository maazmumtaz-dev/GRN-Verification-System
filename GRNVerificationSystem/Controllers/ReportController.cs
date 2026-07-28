using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class ReportController : Controller
    {
        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        //==========================
        // REPORT INDEX
        //==========================

        public ActionResult Index(string searchText)
        {
            var data = db.grn_master
                .Select(x => new ReportMV
                {
                    GrnId = x.GrnId,
                    GrnNo = x.GrnNo,
                    BillNo = x.BillNo,
                    GateNo = x.GateNo,

                    CustomerName = x.customer_master.CustomerName,

                    EntryDate = x.EntryDate,

                    TotalMeters = x.TotalMeters,

                    Status = x.Status
                });

            if (!string.IsNullOrEmpty(searchText))
            {
                data = data.Where(x =>
                    x.GrnNo.Contains(searchText) ||
                    x.BillNo.Contains(searchText) ||
                    x.GateNo.Contains(searchText) ||
                    x.CustomerName.Contains(searchText));
            }

            return View(data.ToList());
        }
    }
}