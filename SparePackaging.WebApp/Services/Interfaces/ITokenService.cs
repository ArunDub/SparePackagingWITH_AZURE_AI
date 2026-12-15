using System.Security.Claims;

namespace SparePackaging.WebApp.Services.Interfaces
{
    public interface ITokenService
    {
        ClaimsPrincipal? ValidateToken(string token);
        bool IsTokenExpired(string token);
    }
}

