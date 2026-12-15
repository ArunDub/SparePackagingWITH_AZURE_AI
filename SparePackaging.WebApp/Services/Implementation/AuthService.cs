using SparePackaging.WebApp.Models;
using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class AuthService:IAuthService
    {
        private readonly HttpClient _httpClient;
        public AuthService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("SparePackagingApi");
        }

        public async Task<TokenResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", loginDto);
            if(!response.IsSuccessStatusCode)
            {
                return null;
            }
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<TokenResponseDto>>();
            if (result != null)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }
        public async Task<TokenResponseDto?> RefreshTokenAsync(string accessToken, string refreshToken)
        {
            var request = new
            {
                JwtToken = accessToken,
                RefreshToken = refreshToken
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/Auth/RefreshJwtToken", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<TokenResponseDto>>();

            if (result != null)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }
    }
}
