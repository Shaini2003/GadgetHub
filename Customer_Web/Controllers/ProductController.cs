using Customer_Web.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Customer_Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly string baseUrl = "https://localhost:7293/api/Products";

        // GET: Product
        public async Task<ActionResult> Index()
        {
            List<Product> productList = new List<Product>();

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true // Dev only
            };

            using (HttpClient client = new HttpClient(handler))
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(baseUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonData = await response.Content.ReadAsStringAsync();
                        productList = JsonConvert.DeserializeObject<List<Product>>(jsonData);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Server error. Please contact administrator.");
                    }
                }
                catch
                {
                    ModelState.AddModelError("", "Cannot connect to API.");
                }
            }

            return View(productList);
        }

        // GET: Product/Details/5
        public async Task<ActionResult> Details(int id)
        {
            Product product = null;

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            using (HttpClient client = new HttpClient(handler))
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync($"{baseUrl}/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonData = await response.Content.ReadAsStringAsync();
                        product = JsonConvert.DeserializeObject<Product>(jsonData);
                    }
                    else
                    {
                        return HttpNotFound();
                    }
                }
                catch
                {
                    return HttpNotFound();
                }
            }

            return View(product);
        }
    }
}
