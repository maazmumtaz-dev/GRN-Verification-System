using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class RoleController : Controller
    {
        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();

        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {
            var data = db.roles
                .Select(x => new RoleMV
                {
                    RoleId = x.RoleId,
                    RoleName = x.RoleName,
                    Status = x.Status
                }).ToList();

            return View(data);
        }

        //==========================
        // CREATE (GET)
        //==========================

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        //==========================
        // CREATE (POST)
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RoleMV model)
        {
            if (ModelState.IsValid)
            {
                role obj = new role();

                obj.RoleName = model.RoleName;
                obj.Status = model.Status;

                db.roles.Add(obj);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        //==========================
        // EDIT (GET)
        //==========================

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var data = db.roles.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            RoleMV model = new RoleMV();

            model.RoleId = data.RoleId;
            model.RoleName = data.RoleName;
            model.Status = data.Status;

            return View(model);
        }

        //==========================
        // EDIT (POST)
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RoleMV model)
        {
            if (ModelState.IsValid)
            {
                var data = db.roles.Find(model.RoleId);

                if (data == null)
                {
                    return HttpNotFound();
                }

                data.RoleName = model.RoleName;
                data.Status = model.Status;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        //==========================
        // DETAILS
        //==========================

        public ActionResult Details(int id)
        {
            var data = db.roles.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            RoleMV model = new RoleMV();

            model.RoleId = data.RoleId;
            model.RoleName = data.RoleName;
            model.Status = data.Status;

            return View(model);
        }

        //==========================
        // DELETE (GET)
        //==========================

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var data = db.roles.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            RoleMV model = new RoleMV();

            model.RoleId = data.RoleId;
            model.RoleName = data.RoleName;
            model.Status = data.Status;

            return View(model);
        }

        //==========================
        // DELETE (POST)
        //==========================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var data = db.roles.Find(id);

            if (data == null)
            {
                return HttpNotFound();
            }

            db.roles.Remove(data);

            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}