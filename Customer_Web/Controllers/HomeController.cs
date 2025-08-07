using Customer_Web.Models;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Customer_Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        private Model1 db = new Model1();

        public HomeController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7293/api/CustomerAuth/");
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // GET: Home/Index (Loads Web.cshtml as the public homepage)
        public ActionResult Index()
        {
            return View("Web");
        }


        // GET: Home/Web (Explicit action for /Home/Web)
        public ActionResult Web()
        {
            return View();
        }

        // GET: Home/Login (Login page)
        public ActionResult Login()
        {
            return View();
        }

        // POST: Home/Login (Handles login form submission)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Email and Password are required.";
                return View();
            }

            var customer = db.Customers.FirstOrDefault(s => s.Email == email && s.Password == password);
            if (customer != null)
            {
                Session["Id"] = customer.CustomerId;
                Session["Email"] = customer.Email;
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid Email or Password.";
                return View();
            }
        }

        // GET: Home/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index");
        }

        // GET: Home/Dashboard
        public ActionResult Dashboard()
        {
            if (Session["Email"] == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.Email = Session["Email"].ToString();
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
    }
}