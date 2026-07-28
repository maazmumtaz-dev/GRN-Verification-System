using System;
using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class UserController : Controller
    {
        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();


        //==========================
        // INDEX
        //==========================

        public ActionResult Index()
        {
            var data = db.users.Select(x => new UserMV
            {
                UserId = x.UserId,
                UserName = x.UserName,
                Email = x.Email,
                PasswordHash = x.PasswordHash,
                RoleId = x.RoleId,
                RoleName = x.role.RoleName,
                Status = x.Status
            }).ToList();

            return View(data);
        }



        //==========================
        // CREATE
        //==========================

        [HttpGet]
        public ActionResult Create()
        {
            UserMV model = new UserMV();

            model.RoleList = db.roles.Select(x => new SelectListItem
            {
                Value = x.RoleId.ToString(),
                Text = x.RoleName
            }).ToList();

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UserMV model)
        {
            if (ModelState.IsValid)
            {
                user obj = new user();

                obj.UserName = model.UserName;
                obj.Email = model.Email;
                obj.PasswordHash = model.PasswordHash;
                obj.RoleId = model.RoleId;
                obj.Status = model.Status;

                db.users.Add(obj);
                db.SaveChanges();

                return RedirectToAction("Index");
            }


            model.RoleList = db.roles.Select(x => new SelectListItem
            {
                Value = x.RoleId.ToString(),
                Text = x.RoleName
            }).ToList();


            return View(model);
        }



        //==========================
        // EDIT
        //==========================

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var user = db.users.Find(id);

            if (user == null)
                return HttpNotFound();


            UserMV model = new UserMV
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                RoleId = user.RoleId,
                Status = user.Status,

                RoleList = db.roles.Select(r => new SelectListItem
                {
                    Value = r.RoleId.ToString(),
                    Text = r.RoleName
                }).ToList()
            };


            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserMV model)
        {

            var user = db.users.Find(model.UserId);


            if (user == null)
                return HttpNotFound();



            user.UserName = model.UserName;
            user.Email = model.Email;
            user.RoleId = model.RoleId;
            user.Status = model.Status;


            if (!string.IsNullOrEmpty(model.PasswordHash))
            {
                user.PasswordHash = model.PasswordHash;
            }


            db.SaveChanges();


            return RedirectToAction("Index");
        }





        //==========================
        // DETAILS
        //==========================

        public ActionResult Details(int id)
        {
            var data = db.users.Find(id);

            if (data == null)
                return HttpNotFound();


            UserMV model = new UserMV();

            model.UserId = data.UserId;
            model.UserName = data.UserName;
            model.Email = data.Email;
            model.RoleName = data.role.RoleName;
            model.Status = data.Status;


            return View(model);
        }




        //==========================
        // DELETE
        //==========================

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var data = db.users.Find(id);

            if (data == null)
                return HttpNotFound();


            UserMV model = new UserMV();

            model.UserId = data.UserId;
            model.UserName = data.UserName;
            model.Email = data.Email;
            model.RoleName = data.role.RoleName;
            model.Status = data.Status;


            return View(model);
        }



        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {

            var data = db.users.Find(id);


            if (data == null)
                return HttpNotFound();


            db.users.Remove(data);

            db.SaveChanges();


            return RedirectToAction("Index");
        }





        //================================================
        // PROFILE
        //================================================

        [HttpGet]
        public ActionResult UserProfile()
        {

            int userId = Convert.ToInt32(Session["UserId"]);


            var data = db.users.Find(userId);


            if (data == null)
                return HttpNotFound();



            UserMV model = new UserMV();


            model.UserId = data.UserId;
            model.UserName = data.UserName;
            model.Email = data.Email;
            model.RoleName = data.role.RoleName;
            model.Status = data.Status;


            return View(model);
        }





        //================================================
        // CHANGE PASSWORD GET
        //================================================

        [HttpGet]
        public ActionResult ChangePassword()
        {
            return View();
        }





        //================================================
        // CHANGE PASSWORD POST
        //================================================


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(
            string OldPassword,
            string NewPassword,
            string ConfirmPassword)
        {


            int userId = Convert.ToInt32(Session["UserId"]);



            var user = db.users.Find(userId);



            if (user == null)
                return HttpNotFound();




            if (user.PasswordHash != OldPassword)
            {
                ViewBag.Error = "Old Password is incorrect";
                return View();
            }




            if (NewPassword != ConfirmPassword)
            {
                ViewBag.Error = "New Password and Confirm Password not matched";
                return View();
            }




            user.PasswordHash = NewPassword;


            db.SaveChanges();



            ViewBag.Success = "Password Changed Successfully";


            return View();

        }

    }
}