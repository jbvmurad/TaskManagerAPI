using Microsoft.AspNetCore.Mvc;
using TaskManager.Business.Services.Abstract;
using TaskManager.DTO.DTOs.AuthDTOs;

namespace TaskManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid data format");
            }

            var result = await _authService.LoginAsync(request);

            if (string.IsNullOrEmpty(result.Token))
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }
    }
}