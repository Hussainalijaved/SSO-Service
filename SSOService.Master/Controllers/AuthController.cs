using MasterAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSOService.Application.DTOs.Login;

namespace MasterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IHttpClientFactory _client;
        public AuthController(IHttpClientFactory client)
        {
            _client = client;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var http = _client.CreateClient("SSO");
            var response = await http.PostAsJsonAsync("Auth/login", dto);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var http = _client.CreateClient("SSO");
            var response = await http.PostAsJsonAsync("Auth/register", dto);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }

       
    }
}
