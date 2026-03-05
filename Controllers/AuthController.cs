using Microsoft.AspNetCore.Mvc;
using ExchangeRateAPI.DTOs.Request;
using ExchangeRateAPI.DTOs.Response;
using ExchangeRateAPI.Services.Interfaces;

namespace ExchangeRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Autenticar usuario y obtener token JWT
        /// </summary>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = _authService.Authenticate(request);
                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Credenciales inválidas" });
            }
        }
    }
}