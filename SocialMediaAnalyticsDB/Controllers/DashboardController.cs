using System.Linq;
using System.Web.Mvc;
using SocialMediaAnalyticsDB.Models;

namespace SocialMediaAnalyticsDB.Controllers
{
    public class DashboardController : Controller
    {
        SocialMediaContext db = new SocialMediaContext();

        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.TotalUsers = db.Users.Count();
            ViewBag.TotalPosts = db.Posts.Count();
            ViewBag.TotalLikes = db.Likes.Count();
            ViewBag.TotalComments = db.Comments.Count();
            ViewBag.TotalShares = db.Shares.Count();

            return View();
        }
    }
}