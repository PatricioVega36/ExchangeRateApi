using ExchangeRateAPI.DTOs.Request;
using ExchangeRateAPI.DTOs.Response;

namespace ExchangeRateAPI.Services.Interfaces
{
    public interface IAuthService
    {
        AuthResponse Authenticate(LoginRequest request);
    }
}