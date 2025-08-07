using Customer_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Customer_Web.Controllers
{
    public class OrderItemController : Controller
    {
        private Model1 db = new Model1();

        // GET: OrderItem/Index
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

            // Filter order items by the logged-in customer's ID through related orders
            var customerOrderItems = db.OrderItems
                .Where(oi => oi.Order.CustomerId == customerId)
                .ToList();

            return View(customerOrderItems);
        }

        // GET: OrderItem/Details/5
        public ActionResult Details(int id)
        {
            using (Model1 dbmodel = new Model1())
            {
                var orderItem = dbmodel.OrderItems
                    .Where(oi => oi.OrderItemId == id)
                    .FirstOrDefault();

                if (orderItem == null)
                {
                    return HttpNotFound();
                }

                return View(orderItem);
            }
        }
    }
}