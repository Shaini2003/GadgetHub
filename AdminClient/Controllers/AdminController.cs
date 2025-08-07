using AdminClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Admin.Controllers
{
    public class AdminController : Controller
    {
        private readonly string apiBase = "https://localhost:7293/api/Admins";

        // GET: Admin
        public async Task<ActionResult> Index()
        {
            List<AdminClient.Models.Admin> admins = new List<AdminClient.Models.Admin>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiBase);
                var response = await client.GetAsync("");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    admins = JsonConvert.DeserializeObject<List<AdminClient.Models.Admin>>(data);
                }
            }

            return View(admins);
        }

        // GET: Admin/Details/5
        public async Task<ActionResult> Details(int id)
        {
            AdminClient.Models.Admin admin = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    admin = JsonConvert.DeserializeObject<AdminClient.Models.Admin>(data);
                }
            }

            return View(admin);
        }

        // GET: Admin/Create
        public ActionResult Create() => View();

        // POST: Admin/Create
        [HttpPost]
        public async Task<ActionResult> Create(AdminClient.Models.Admin admin)
        {
            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(admin);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(apiBase, content);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction("Index");
            }

            return View(admin);
        }

        // GET: Admin/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            AdminClient.Models.Admin admin = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    admin = JsonConvert.DeserializeObject<AdminClient.Models.Admin>(data);
                }
            }

            return View(admin);
        }


        // POST: Admin/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id, AdminClient.Models.Admin admin)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(admin);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PutAsync($"{apiBase}/{id}", content);

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error updating admin.");
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Exception: " + ex.Message);
            }

            return View(admin);
        }


        // GET: Admin/Delete/
        public async Task<ActionResult> Delete(int id)
        {
            AdminClient.Models.Admin admin = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    admin = JsonConvert.DeserializeObject<AdminClient.Models.Admin>(data);
                }
            }

            return View(admin);
        }

        // POST: Admin/Delete/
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
