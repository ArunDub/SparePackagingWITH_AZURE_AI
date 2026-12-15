using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SparePackaging.WebApp.Models;
using SparePackaging.WebApp.Services.Interfaces;
namespace SparePackaging.WebApp.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _service;
        private readonly ITokenService _token;
        public LoginModel(IAuthService service, ITokenService token)
        {
            _service = service;
            _token = token;
        }
        [BindProperty] public LoginDto login { get; set; } = new();
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            else
            {
                var result = await _service.LoginAsync(login);

                if (result == null || string.IsNullOrWhiteSpace(result.JwtToken))
                {
                    ModelState.AddModelError("", "Login Failed");
                    return Page();
                }

                // Token Validation
                var principal = _token.ValidateToken(result.JwtToken);

                if (principal == null)
                {
                    ModelState.AddModelError("", "Invalid Token");
                    return Page();
                }

                //await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                //return RedirectToPage("/Index");
                var authProperties = new AuthenticationProperties();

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

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    authProperties);

                return RedirectToPage("/Index");
            }
        }
        public async Task<IActionResult> OnPostLogoutAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Account/Login");
        }
    }
}
