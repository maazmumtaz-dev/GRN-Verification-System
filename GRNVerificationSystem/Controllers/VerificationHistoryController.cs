using System;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class VerificationHistoryController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {

            var data = db.verification_history
                .Select(x => new VerificationHistoryMV
                {

                    HistoryId = x.HistoryId,

                    VerificationItemId = x.VerificationItemId,

                    OldLength = x.OldLength,

                    NewLength = x.NewLength,


                    OldFabric = x.OldFabric,

                    NewFabric = x.NewFabric,


                    OldColor = x.OldColor,

                    NewColor = x.NewColor,


                    EditedBy = x.EditedBy,

                    EditedDate = x.EditedDate,


                    OldFabricName = x.fabric_master.FabricName,

                    NewFabricName = x.fabric_master1.FabricName,


                    OldColorName = x.color_master.ColorName,

                    NewColorName = x.color_master1.ColorName


                }).ToList();



            return View(data);

        }







        //==========================
        // DETAILS
        //==========================

        public ActionResult Details(int id)
        {


            var data = db.verification_history
                .Find(id);



            if (data == null)
            {
                return HttpNotFound();
            }




            VerificationHistoryMV model = new VerificationHistoryMV();



            model.HistoryId = data.HistoryId;


            model.VerificationItemId = data.VerificationItemId;


            model.OldLength = data.OldLength;


            model.NewLength = data.NewLength;


            model.OldFabric = data.OldFabric;


            model.NewFabric = data.NewFabric;


            model.OldColor = data.OldColor;


            model.NewColor = data.NewColor;


            model.EditedBy = data.EditedBy;


            model.EditedDate = data.EditedDate;



            model.OldFabricName = data.fabric_master?.FabricName;


            model.NewFabricName = data.fabric_master1?.FabricName;


            model.OldColorName = data.color_master?.ColorName;


            model.NewColorName = data.color_master1?.ColorName;



            return View(model);

        }









        //==========================
        // DELETE
        //==========================

        public ActionResult Delete(int id)
        {


            var data = db.verification_history
                .Find(id);



            if (data == null)
            {
                return HttpNotFound();
            }




            db.verification_history.Remove(data);


            db.SaveChanges();



            return RedirectToAction("Index");


        }



    }
}