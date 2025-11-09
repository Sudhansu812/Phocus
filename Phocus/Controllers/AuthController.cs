using Microsoft.AspNetCore.Mvc;
using Phocus.Models.DTOs;
using Phocus.Models.HTTP;
using Phocus.Services.Interfaces;

namespace Phocus.Controllers
{
    [ApiController, Route("api/[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost]
        public async Task<IActionResult> Authenticate([FromBody] LogInDto user)
        {
            CustomHttpResponse<AuthenticationResponse>? response = await _authService.Authenticate(user);
            return StatusCode((int)response.StatusCode, response.Data);
        }

        [HttpPost("logout")]
        public IActionResult LogOut()
        {
            return Ok();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto user)
        {
            CustomHttpResponse<AuthenticationResponse> response = await _authService.Register(user);
            return StatusCode((int)response.StatusCode, response.Data);
        }
    }
}
