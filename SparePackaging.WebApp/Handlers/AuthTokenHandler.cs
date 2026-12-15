using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using SparePackaging.WebApp.Services.Interfaces;
using System.Net;
using System.Net.Http.Headers;

namespace SparePackaging.WebApp.Handlers
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenService _tokenService;
        private readonly IAuthService _authService;

        public AuthTokenHandler(IHttpContextAccessor httpContextAccessor, ITokenService tokenService,IAuthService authService)
        {
            _httpContextAccessor = httpContextAccessor;
            _tokenService = tokenService;
            _authService = authService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext != null)
            {
                var accessToken = await httpContext.GetTokenAsync("access_token");

                // NEW: Refresh Token प्राप्त करना
                var refreshToken = await httpContext.GetTokenAsync("refresh_token");

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    // NEW: Token की expiry check करना
                    bool isExpired = _tokenService.IsTokenExpired(accessToken);

                    if (isExpired)
                    {
                        if (string.IsNullOrWhiteSpace(refreshToken) ||
                            httpContext.Response.HasStarted)
                        {
                            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                        }

                        var result = await _authService.RefreshTokenAsync(accessToken, refreshToken);

                        if (result == null ||  string.IsNullOrWhiteSpace(result.JwtToken) || string.IsNullOrWhiteSpace(result.RefreshToken))
                        {
                            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                        }
                        var isNewToken = accessToken != result.JwtToken;

                        var isNewTokenExpired = _tokenService.IsTokenExpired(result.JwtToken);

                        // नए JWT को Validate करना
                        var principal = _tokenService.ValidateToken(result.JwtToken);


                        if (principal == null)
                        {
                            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                        }

                        // Existing Authentication Properties प्राप्त करना
                        var authResult = await httpContext.AuthenticateAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme);

                        var authProperties = authResult.Properties;

                        if (authProperties == null)
                        {
                            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                        }

                        // नए Tokens Store करना
                        var tokens = new List<AuthenticationToken>();

                        tokens.Add(new AuthenticationToken
                        {
                            Name = "access_token",
                            Value = result.JwtToken
                        });

                        tokens.Add(new AuthenticationToken
                        {
                            Name = "refresh_token",
                            Value = result.RefreshToken
                        });

                        authProperties.StoreTokens(tokens);

                        await httpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            principal,
                            authProperties);

                        // पुराने Access Token की जगह नया Access Token
                        accessToken = result.JwtToken;
                    }

                    request.Headers.Authorization =new AuthenticationHeaderValue("Bearer", accessToken);
                }
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}