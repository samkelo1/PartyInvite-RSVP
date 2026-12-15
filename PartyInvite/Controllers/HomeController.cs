using PartyInvite.Models;
using System;
using System.Web.Mvc;

namespace PartyInvite.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            int hour = DateTime.Now.Hour;
            ViewBag.Greeting = hour < 12 ? "Good Morning" : "Good Afternoon";
            return View();
           
        }
        [HttpGet]
        public ViewResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RsvpForm(GuestResponse guestResponse)
        {
            if (ModelState.IsValid)
            {
                // Configure a mail provider outside source control before enabling notifications.
                // Never store SMTP credentials in a view or in this repository.
                return View("Thanks", guestResponse);
            }
            else
            {
                return View(guestResponse);
            }
        }
    }
}
