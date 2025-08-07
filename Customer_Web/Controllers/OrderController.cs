using Customer_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Customer_Web.Controllers
{
    public class OrderController : Controller
    {
        // GET: Order
        private Model1 db = new Model1();

        // GET: Order/Index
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

            // Filter orders by the logged-in customer's ID
            var customerOrders = db.Orders
                .Where(o => o.CustomerId == customerId)
                .ToList();

            return View(customerOrders);
        }

        // GET: Customer/Details/5
        public ActionResult Details(int id)
        {
            using (Model1 dbmodel = new Model1())
            {
                return View(dbmodel.Orders.Where(x => x.OrderId == id).FirstOrDefault());
            }

        }

    }
}
