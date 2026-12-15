using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SparePackaging.Application.AppSettings;
using SparePackaging.WebApp.Services.Interfaces;
using SparePackaging.WebApp.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class TokenService : ITokenService
    {
        private readonly IOptions<JwtSettings> _jwtSettings;

        public TokenService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings;
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }

            var tokenHandler = new JwtSecurityTokenHandler();

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = _jwtSettings.Value.Issuer,
                ValidAudience = _jwtSettings.Value.Audience,

                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Value.SigningKey)),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha512
                },

                ClockSkew = TimeSpan.Zero
            };

            try
            {
                //var jwtToken = tokenHandler.ReadJwtToken(token);

                //var tokenAudience = jwtToken.Audiences.ToList();

                //var configuredAudience = _jwtSettings.Value.Audience;

                //var tokenIssuer = jwtToken.Issuer;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out _);

                return principal;
            }
            catch (SecurityTokenException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
        public bool IsTokenExpired(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return true;
            }

            var tokenHandler = new JwtSecurityTokenHandler();

            if (!tokenHandler.CanReadToken(token))
            {
                return true;
            }

            var jwtToken = tokenHandler.ReadJwtToken(token);

            return jwtToken.ValidTo <= DateTime.UtcNow;
        }
    }
}



