using Customer_Web.ViewModels;
using Customer_Web.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Customer_Web.Controllers
{
    public class CartController : Controller
    {
        private readonly string productApiUrl = "https://localhost:7293/api/Products";
        private readonly string orderApiUrl = "https://localhost:7293/api/Orders";

        // Add to cart
        public async Task<ActionResult> AddToCart(int id)
        {
            // 1. Get product details from API
            Product product = null;
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
            };
            using (HttpClient client = new HttpClient(handler))
            {
                HttpResponseMessage resp = await client.GetAsync($"{productApiUrl}/{id}");
                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();
                    product = JsonConvert.DeserializeObject<Product>(json);
                }
            }

            if (product == null) return HttpNotFound();

            // 2. Add to session cart
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var existing = cart.FirstOrDefault(c => c.ProductId == id);

            if (existing != null)
                existing.Quantity++;
            else
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = 1
                });

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        // Show cart
        public ActionResult Index()
        {
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            return View(cart);
        }

        // Remove item
        public ActionResult Remove(int id)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(c => c.ProductId == id);
                if (item != null) cart.Remove(item);
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> Checkout()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
                return RedirectToAction("Index");

            // TODO: Replace with logged-in customer ID
            int customerId = 1;

            var orderDto = new OrderCreateDTO
            {
                CustomerId = customerId,
                OrderDate = DateTime.Now,
                OrderItems = cart.Select(c => new OrderItemDTO
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity
                }).ToList()
            };

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
            };

            using (var client = new HttpClient(handler))
            {
                var json = JsonConvert.SerializeObject(orderDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://localhost:7293/api/Orders", content);

                
                    TempData["SuccessMessage"] = "✅ Order placed successfully!";
                    return RedirectToAction("Index");
                
            }
        }


    }
}
