using System.Linq;
using System.Web.Mvc;
using DatabaseLayer;
using GRNVerificationSystem.Models;

namespace GRNVerificationSystem.Controllers
{
    public class LoginController : Controller
    {

        GRN_Verification_DBEntities db = new GRN_Verification_DBEntities();



        //==========================
        // LOGIN GET
        //==========================

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }



        //==========================
        // LOGIN POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(LoginMV model)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("<br/>",
                    ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                
            }

            var user = db.users.FirstOrDefault(x =>
                x.UserName == model.UserName &&
                x.PasswordHash == model.Password);

            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.UserName;
                Session["RoleId"] = user.RoleId;
                Session["RoleName"] = user.role.RoleName;

                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Invalid Username or Password";
            return View(model);
        }


        //==========================
        // FORGOT PASSWORD GET
        //==========================

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }




        //==========================
        // FORGOT PASSWORD POST
        //==========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(ForgotPasswordMV model)
        {

            if (ModelState.IsValid)
            {

                var user = db.users.FirstOrDefault(x =>
                    x.Email == model.Email
                );


                if (user != null)
                {

                    user.PasswordHash = model.NewPassword;

                    db.SaveChanges();


                    ViewBag.Success =
                    "Password Updated Successfully";


                    return View();

                }


                ViewBag.Error =
                "Email not found";

            }


            return View(model);

        }




        //==========================
        // LOGOUT
        //==========================

        public ActionResult Logout()
        {

            Session.Clear();

            Session.Abandon();


            return RedirectToAction(
                "Index",
                "Login"
            );

        }

    }
}