using DistributorClient.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DistributorClient.Services
{
    public static class ApiService
    {
        private static readonly HttpClient client = new HttpClient();
        private static readonly string baseUrl = "https://localhost:7293/api/DistributorAuth";

        public static async Task<string> LoginAsync(string email, string password)
        {
            var loginObj = new LoginRequest
            {
                Email = email,
                Password = password
            };

            var json = JsonConvert.SerializeObject(loginObj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{baseUrl}/login", content);
            if (response.IsSuccessStatusCode)
                return "Success";
            else
                return $"Failed: {await response.Content.ReadAsStringAsync()}";
        }
        
    }
}
