
using System.Collections.Generic;
using System.Web.Mvc;
using Feedback_Management.Models;

namespace Feedback_Management.Controllers
{
    public class FeedbackController : Controller
    {
        static List<Feedback> feedback =
            new List<Feedback>();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Feedback data)
        {
            feedback.Add(data);
            return RedirectToAction("List");
        }

        public ActionResult List()
        {
            return View(feedback);
        }
    }
}
