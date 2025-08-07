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
    public class DistributorController : Controller
    {
        private readonly string apiBase = "https://localhost:7293/api/Distributors";

        // GET: Distributor
        public async Task<ActionResult> Index()
        {
            List<Distributor> distributors = new List<Distributor>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiBase);
                var response = await client.GetAsync("");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    distributors = JsonConvert.DeserializeObject<List<Distributor>>(data);
                }
            }

            return View(distributors);
        }

        // GET: Distributor/Details/5
        public async Task<ActionResult> Details(int id)
        {
            Distributor distributor = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    distributor = JsonConvert.DeserializeObject<Distributor>(data);
                }
            }

            return View(distributor);
        }

        // GET: Distributor/Create
        public ActionResult Create() => View();

        // POST: Distributor/Create
        [HttpPost]
        public async Task<ActionResult> Create(Distributor distributor)
        {
            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(distributor);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(apiBase, content);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction("Index");
            }

            return View(distributor);
        }

        // GET: Distributor/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            Distributor distributor = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    distributor = JsonConvert.DeserializeObject<Distributor>(data);
                }
            }

            return View(distributor);
        }

        // POST: Distributor/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id, Distributor distributor)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(distributor);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PutAsync($"{apiBase}/{id}", content);

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error updating distributor.");
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Exception: " + ex.Message);
            }

            return View(distributor);
        }

        // GET: Distributor/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            Distributor distributor = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    distributor = JsonConvert.DeserializeObject<Distributor>(data);
                }
            }

            return View(distributor);
        }

        // POST: Distributor/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            using (var client = new HttpClient())
            {
                var response = await client.DeleteAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                    return RedirectToAction("Index");
            }

            return View();
        }
    }
}
