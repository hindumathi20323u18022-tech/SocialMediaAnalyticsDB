using System.Linq;
using System.Web.Mvc;
using SocialMediaAnalyticsDB.Models;

namespace SocialMediaAnalyticsDB.Controllers
{
    public class AccountController : Controller
    {
        SocialMediaContext db = new SocialMediaContext();

        // Register Page
        public ActionResult Register()
        {
            return View();
        }

        // Register User
        [HttpPost]
        public ActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // Login Page
        public ActionResult Login()
        {
            return View();
        }

        // Login User
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(x =>
                    x.Email == email &&
                    x.Password == password);

            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.UserName;

                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Message = "Invalid Email or Password";

            return View();
        }

        // Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}