using ExchangeRateAPI.DTOs.Request;
using ExchangeRateAPI.DTOs.Response;
using ExchangeRateAPI.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ExchangeRateAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;

        // Usuarios hardcodeados para demostración
        private readonly Dictionary<string, string> _users = new()
        {
            { "admin", "admin123" },
            { "user", "user123" }
        };

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public AuthResponse Authenticate(LoginRequest request)
        {
            // Validar credenciales
            if (!_users.TryGetValue(request.Username, out var password) || password != request.Password)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            // Generar JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, request.Username)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return new AuthResponse
            {
                Token = tokenString,
                Expiration = token.ValidTo
            };
        }
    }
}