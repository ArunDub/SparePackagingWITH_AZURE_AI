using SparePackaging.WebApp.Models;

namespace SparePackaging.WebApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> LoginAsync(LoginDto loginDto);
        Task<TokenResponseDto?> RefreshTokenAsync(string accessToken, string refreshToken);
    }
}
