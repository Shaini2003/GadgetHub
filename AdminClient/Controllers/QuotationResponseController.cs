using AdminClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace AdminClient.Controllers
{
    public class QuotationResponseController : Controller
    {
        private readonly string apiBase = "https://localhost:7293/api/QuotationResponse";

        // GET: QuotationResponse
        public async Task<ActionResult> Index()
        {
            List<QuotationRespons> responses = new List<QuotationRespons>();

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(apiBase);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    responses = JsonConvert.DeserializeObject<List<QuotationRespons>>(json);
                }
                else
                {
                    ModelState.AddModelError("", "Failed to load quotation responses from API.");
                }
            }

            return View(responses);
        }

        // GET: QuotationResponse/Details/5
        public async Task<ActionResult> Details(int id)
        {
            QuotationRespons quotationResponse = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    quotationResponse = JsonConvert.DeserializeObject<QuotationRespons>(json);
                }
                else
                {
                    return HttpNotFound();
                }
            }

            return View(quotationResponse);
        }
    }
}
