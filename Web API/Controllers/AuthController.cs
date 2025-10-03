using Application.Services;
using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using static Application.DTOs.Auth.AuthDTOs;

namespace Web_API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        private readonly ErrorLogService _errorLogging;

        public AuthController(AuthService auth, ErrorLogService errorLogging)
        {
            _auth = auth;
            _errorLogging= errorLogging;
        }

        // POST: /api/auth/register
        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterRequest req)
        {
            try
            {
                var res = await _auth.RegisterAsync(req);
                return Created(string.Empty, res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
        {
            try
            {
                var res = await _auth.LoginAsync(req);
                return Ok(res);
            }
            catch (Exception ex)
            {
                await _errorLogging.LogAsync(
               HttpContext.Request.Path,
               "Failed Login",
               $"Request: {JsonConvert.SerializeObject(req)}"
       );
                return BadRequest(new { error = ex.Message });
            }

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            var users = await _auth.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("TestErrorLogging")]
        public IActionResult TestErrorLogging()
        {
            throw new Exception("Auto Generated Error intercepted by Middleware");
        }

    }
}
