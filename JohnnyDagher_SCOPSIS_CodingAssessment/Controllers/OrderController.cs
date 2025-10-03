using JohnnyDagher_SCOPSIS_CodingAssessment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static JohnnyDagher_SCOPSIS_CodingAssessment.Models.CustomerDTO;
using static JohnnyDagher_SCOPSIS_CodingAssessment.Models.ItemDTO;
using static JohnnyDagher_SCOPSIS_CodingAssessment.Models.OrderDTO;

namespace JohnnyDagher_SCOPSIS_CodingAssessment.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(Guid? customerId)
        {
            var client = _httpClientFactory.CreateClient("BackendApi");

            // Get customers for filter dropdown
            var customers = await client.GetFromJsonAsync<List<CustomerDto>>("api/customers");
            ViewBag.Customers = customers;

            // Keep selected value in ViewBag to retain after refresh
            ViewBag.SelectedCustomerId = customerId;

            List<OrderHeaderResponse> orders;
            if (customerId.HasValue && customerId.Value != Guid.Empty)
            {
                orders = await client.GetFromJsonAsync<List<OrderHeaderResponse>>($"api/orders/by-customer/{customerId}");
            }
            else
            {
                orders = await client.GetFromJsonAsync<List<OrderHeaderResponse>>("api/orders");
            }

            return View(orders ?? new List<OrderHeaderResponse>());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient("BackendApi");

            var items = await client.GetFromJsonAsync<List<ItemDto>>("api/items");
            var customers = await client.GetFromJsonAsync<List<CustomerDto>>("api/customers");

            ViewBag.Items = items ?? new List<ItemDto>();
            ViewBag.Customers = customers ?? new List<CustomerDto>();

            return View(new CreateOrderViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateOrderViewModel model)
        {
            var client = _httpClientFactory.CreateClient("BackendApi");

            if (!ModelState.IsValid)
            {
                ViewBag.Items = await client.GetFromJsonAsync<List<ItemDto>>("api/items") ?? new List<ItemDto>();
                ViewBag.Customers = await client.GetFromJsonAsync<List<CustomerDto>>("api/customers") ?? new List<CustomerDto>();
                return View(model);
            }

            var request = new
            {
                CustomerId = model.CustomerId,
                UserID = model.UserId,
                Lines = model.Lines.Select(l => new
                {
                    ItemId = l.ItemId,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice
                }).ToList()
            };

            var response = await client.PostAsJsonAsync("api/orders", request);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Order created successfully!";
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"Failed to create order: {error}";

            ViewBag.Items = await client.GetFromJsonAsync<List<ItemDto>>("api/items") ?? new List<ItemDto>();
            ViewBag.Customers = await client.GetFromJsonAsync<List<CustomerDto>>("api/customers") ?? new List<CustomerDto>();
            return View(model);
        }
    }
}
