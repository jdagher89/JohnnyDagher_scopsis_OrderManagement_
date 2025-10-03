using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static JohnnyDagher_SCOPSIS_CodingAssessment.Models.CustomerDTO;

namespace JohnnyDagher_SCOPSIS_CodingAssessment.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("BackendApi");
            var customers = await client.GetFromJsonAsync<List<CustomerDto>>("api/customers");
            return View(customers);
        }
    }
}
