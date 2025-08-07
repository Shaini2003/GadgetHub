using AdminClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace AdminClient.Controllers
{
    public class QuotationRequestController : Controller
    {
        // API Base URL
        private readonly string apiBase = "https://localhost:7293/api/QuotationRequest";

        // GET: QuotationRequest
        public async Task<ActionResult> Index()
        {
            List<QuotationRequest> requests = new List<QuotationRequest>();

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(apiBase);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    requests = JsonConvert.DeserializeObject<List<QuotationRequest>>(json);
                }
                else
                {
                    ModelState.AddModelError("", "Failed to load quotation requests from API.");
                }
            }

            return View(requests);
        }

        // GET: QuotationRequest/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: QuotationRequest/Create
        [HttpPost]
        public async Task<ActionResult> Create(QuotationRequest request)
        {
            try
            {
                request.RequestedDate = DateTime.UtcNow; // Automatically set date

                using (var client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(request);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(apiBase, content);

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }

                    ModelState.AddModelError("", "Failed to create quotation request.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Exception: " + ex.Message);
            }

            return View(request);
        }
    }
}
