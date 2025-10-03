using Core.Domain.Entities;
using Infrastructure.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace JohnnyDagher_SCOPSIS_CodingAssessment.Controllers
{
    [Authorize]
    public class AuditLogsController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public AuditLogsController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient("BackendApi");
            var response = await client.GetAsync("/api/auditlogs");

            if (!response.IsSuccessStatusCode)
            {
                return View("Error");
            }

            var json = await response.Content.ReadAsStringAsync();
            var logs = JsonSerializer.Deserialize<List<AuditLog>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(logs);
        }
    }
}
