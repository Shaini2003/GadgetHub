using AdminClient.Models;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
public class HomeController : Controller
{
    private readonly HttpClient _httpClient;

    public HomeController()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7293/api/AdminAuth/"); // Update with your API base URL
    }

    private Model1 db = new Model1();

    // GET: Home/Index
    public ActionResult Index()
    {
        return View();
    }

    // POST: Home/Index
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Index(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ViewBag.ErrorMessage = "Email and Password are required.";
            return View();
        }

        // Check if the user exists in the admin table
        var admin = db.Admins.FirstOrDefault(s => s.Email == email && s.Password == password);
        if (admin != null)
        {
            // Successful login
            // Set session or authentication cookies here
            Session["Id"] = admin.AdminId; // Store the supplier ID in the session
            Session["Email"] = admin.Email; // Store the supplier email in the session

            return RedirectToAction("Dashboard"); // Redirect to the dashboard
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
        // Clear the session
        Session.Clear();
        Session.Abandon();

        // Redirect to the login page
        return RedirectToAction("Index");
    }

    // GET: Home/Register
    public ActionResult Register()
    {
        return View();
    }

    // POST: Home/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Register(string email, string password, string confirmPassword)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
        {
            ViewBag.ErrorMessage = "All fields are required.";
            return View();
        }

        if (password != confirmPassword)
        {
            ViewBag.ErrorMessage = "Passwords do not match.";
            return View();
        }

        var registerData = new { Email = email, Password = password };
        var json = JsonConvert.SerializeObject(registerData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Call the SuppliersAuthController register endpoint
        HttpResponseMessage response = await _httpClient.PostAsync("register", content);

        if (response.IsSuccessStatusCode)
        {
            ViewBag.SuccessMessage = "Registration successful. Please login.";
            return RedirectToAction("Index");
        }
        else
        {
            ViewBag.ErrorMessage = "Registration failed. Please try again.";
            return View();
        }
    }

    // GET: Home/Dashboard
    public ActionResult Dashboard()
    {
        if (Session["Email"] != null)
        {
            ViewBag.Email = Session["Email"].ToString();
        }
        else
        {
            return RedirectToAction("Index"); // Redirect to login if session expired
        }

        return View();
    }




}
