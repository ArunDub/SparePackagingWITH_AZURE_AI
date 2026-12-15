using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SparePackaging.WebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task OnGetAsync()
        {
            //var accessToken = await HttpContext.GetTokenAsync("access_token");

            //var refreshToken = await HttpContext.GetTokenAsync("refresh_token");

            //var hasAccessToken = !string.IsNullOrWhiteSpace(accessToken);

            //var hasRefreshToken = !string.IsNullOrWhiteSpace(refreshToken);

            var client = _httpClientFactory.CreateClient("SparePackagingSecureApi");

            var response = await client.GetAsync("api/VendorMaster");

            var statusCode = response.StatusCode;
        }
    }
    //these code for testing
}    

