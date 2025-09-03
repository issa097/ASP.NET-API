using ConsumeApiProject.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using APIProducerProject.Model;
using System.Text;

namespace ConsumeApiProject.Controllers
{
    public class ProductController1 : Controller
    {
        Uri addressUrl = new Uri("http://localhost:5066/api/Products");
        private readonly HttpClient _httpClient;

        public ProductController1()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = addressUrl;
        }

        // GET: /ProductController1
        [HttpGet]
        public IActionResult Index(string searchString)
        {
            List<ShowProduct> products = new List<ShowProduct>();
            HttpResponseMessage response1 = _httpClient.GetAsync(addressUrl).Result;
            if (response1.IsSuccessStatusCode)
            {
                string DataString = response1.Content.ReadAsStringAsync().Result;
                products = JsonConvert.DeserializeObject<List<ShowProduct>>(DataString);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products
                    .Where(p => p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["CurrentFilter"] = searchString;
            return View(products);
        }

        // GET: /ProductController1/Create
        [HttpGet]
        public IActionResult Details(int id)
        {
            ShowProduct product = null;

            // بناء الرابط مع الـ ID
            HttpResponseMessage response = _httpClient.GetAsync($"{addressUrl}/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                string dataString = response.Content.ReadAsStringAsync().Result;
                product = JsonConvert.DeserializeObject<ShowProduct>(dataString);
            }

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }



    }
}
