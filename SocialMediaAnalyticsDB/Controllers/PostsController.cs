using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SocialMediaAnalyticsDB.Models;

namespace SocialMediaAnalyticsDB.Controllers
{
    public class PostsController : Controller
    {
        SocialMediaContext db = new SocialMediaContext();

        // Display Posts
        public ActionResult Index()
        {
            var posts = db.Posts.Include(p => p.User).ToList();
            return View(posts);
        }

        // Create Page
        public ActionResult Create()
        {
            ViewBag.UserId = new SelectList(db.Users, "UserId", "UserName");
            return View();
        }

        // Save Post
        [HttpPost]
        public ActionResult Create(Post post)
        {
            if (ModelState.IsValid)
            {
                post.PostDate = DateTime.Now;
                db.Posts.Add(post);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.UserId = new SelectList(db.Users, "UserId", "UserName", post.UserId);
            return View(post);
        }

        // Edit
        public ActionResult Edit(int? id)
        {
            var post = db.Posts.Find(id);

            if (post == null)
                return HttpNotFound();

            ViewBag.UserId = new SelectList(db.Users, "UserId", "UserName", post.UserId);
            return View(post);
        }

        [HttpPost]
        public ActionResult Edit(Post post)
        {
            if (ModelState.IsValid)
            {
                db.Entry(post).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.UserId = new SelectList(db.Users, "UserId", "UserName", post.UserId);
            return View(post);
        }

        // Delete
        public ActionResult Delete(int id)
        {
            var post = db.Posts.Find(id);

            if (post == null)
                return HttpNotFound();

            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var post = db.Posts.Find(id);

            db.Posts.Remove(post);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Details
        public ActionResult Details(int id)
        {
            var post = db.Posts.Include(p => p.User)
                               .FirstOrDefault(p => p.PostId == id);

            if (post == null)
                return HttpNotFound();

            return View(post);
        }
    }
}