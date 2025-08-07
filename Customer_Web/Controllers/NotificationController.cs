using Customer_Web.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Customer_Web.Controllers
{
    public class NotificationController : Controller
    {
        private Model1 db = new Model1();

        // GET: Notification/Index
        [HttpGet]
        public ActionResult Index()
        {
            // Check if customer is logged in
            if (Session["Id"] == null)
            {
                return RedirectToAction("Index", "Home"); // Redirect to login if not authenticated
            }

            // Get the logged-in customer's ID from session
            int customerId = (int)Session["Id"];

            // Filter notifications by the logged-in customer's ID
            var customerNotifications = db.Notifications
                .Where(n => n.CustomerId == customerId)
                .OrderByDescending(n => n.CreatedAt) // Order by most recent
                .ToList();

            return View(customerNotifications);
        }

        // GET: Notification/Details/5
        public ActionResult Details(int id)
        {
            using (Model1 dbmodel = new Model1())
            {
                var notification = dbmodel.Notifications
                    .Where(n => n.NotificationId == id)
                    .FirstOrDefault();

                if (notification == null)
                {
                    return HttpNotFound();
                }

                return View(notification);
            }
        }
    }
}