using AdminClient.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace AdminClient.Controllers
{
    public class NotificationController : Controller
    {
        private readonly string baseUrl = "https://localhost:7293/api/Notifications";

        // GET: Notification
        public async Task<ActionResult> Index()
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(baseUrl);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<Notification>>(data);
                    return View(list);
                }
                ModelState.AddModelError("", "Error loading notifications.");
                return View(new List<Notification>());
            }
        }

        // GET: Notification/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Notification/Create
        [HttpPost]
        public async Task<ActionResult> Create(NotificationCreateDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(baseUrl, content);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction("Index");

                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", "Error creating notification: " + error);
                return View(model);
            }
        }
    }
}
