using Core.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JohnnyDagher_SCOPSIS_CodingAssessment.Controllers
{
    [Authorize]
    public class ErrorLogsController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public ErrorLogsController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient("BackendApi");
            var response = await client.GetAsync("api/errorlog");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to load error logs.";
                return View(new List<ErrorLog>());
            }

            var logs = await response.Content.ReadFromJsonAsync<List<ErrorLog>>();
            return View(logs ?? new List<ErrorLog>());
        }

        [HttpPost]
        public async Task<IActionResult> GenerateTestError()
        {
            var client = _clientFactory.CreateClient("BackendApi");
            // call the backend AuthController TestErrorLogging
            var response = await client.GetAsync("api/auth/testerrorlogging");

            // We expect this to throw (500), but that's OK — the error will be logged
            if (!response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.InternalServerError)
            {
                TempData["Error"] = $"Failed to trigger test error. Status: {response.StatusCode}";
            }
            else
            {
                TempData["Success"] = "Test error generated successfully. Check logs below.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
