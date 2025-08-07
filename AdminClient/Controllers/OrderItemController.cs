using AdminClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class OrderItemController : Controller
    {
        private readonly string apiBase = "https://localhost:7293/api/OrderItems";

        // GET: OrderItem
        public async Task<ActionResult> Index()
        {
            List<OrderItem> orderItems = new List<OrderItem>();

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(apiBase);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    orderItems = JsonConvert.DeserializeObject<List<OrderItem>>(json);
                }
            }

            return View(orderItems);
        }

        // GET: OrderItem/Details/5
        public async Task<ActionResult> Details(int id)
        {
            OrderItem item = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    item = JsonConvert.DeserializeObject<OrderItem>(json);
                }
            }

            return View(item);
        }

        // GET: OrderItem/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            OrderItem item = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    item = JsonConvert.DeserializeObject<OrderItem>(json);
                }
            }

            return View(item);
        }

        // POST: OrderItem/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id, OrderItem item)
        {
            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(item);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"{apiBase}/{id}", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(item);
        }

       
    }
}
