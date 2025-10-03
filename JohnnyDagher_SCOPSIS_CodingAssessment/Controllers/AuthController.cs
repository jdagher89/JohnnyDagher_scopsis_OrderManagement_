using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using JohnnyDagher_SCOPSIS_CodingAssessment.Models;
using Microsoft.AspNetCore.Identity.Data;
using static JohnnyDagher_SCOPSIS_CodingAssessment.Models.UserDTO;

namespace JohnnyDagher_SCOPSIS_CodingAssessment.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var client = _httpClientFactory.CreateClient("BackendApi");

            var response = await client.PostAsJsonAsync("api/auth/login", new { Email = email, Password = password });

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, result.Name),
            new Claim("UserId", result.UserId.ToString()),
            new Claim(ClaimTypes.Email, result.Email)
        };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string name, string email, string password)
        {
            var client = _httpClientFactory.CreateClient("BackendApi");

            var response = await client.PostAsJsonAsync("api/auth/register", new { Name = name, Email = email, Password = password });

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Registration failed. Please try again.";
                return View();
            }

            TempData["Success"] = "Registration successful. Please log in.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

    }
}
