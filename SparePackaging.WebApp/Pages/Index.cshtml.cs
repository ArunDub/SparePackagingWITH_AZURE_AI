using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SparePackaging.Application.Dtos;
using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Pages
{
    public class IndexModel : PageModel
    {
       // private readonly IHttpClientFactory _httpClientFactory;
        private readonly IDashboardService _dashboardService;


        public IndexModel(IDashboardService dashboardService)//IHttpClientFactory httpClientFactory, 
        {
           // _httpClientFactory = httpClientFactory;
            _dashboardService = dashboardService;
        }
        public DashboardDto? Dashboard { get; set; }

        public string? ErrorMessage { get; set; }
        public async Task OnGetAsync()
        {
            //var accessToken = await HttpContext.GetTokenAsync("access_token");

            //var refreshToken = await HttpContext.GetTokenAsync("refresh_token");

            //var hasAccessToken = !string.IsNullOrWhiteSpace(accessToken);

            //var hasRefreshToken = !string.IsNullOrWhiteSpace(refreshToken);

            //var client = _httpClientFactory.CreateClient("SparePackagingSecureApi");

            //var response = await client.GetAsync("api/VendorMaster");

            //var statusCode = response.StatusCode;
            ApiResponse<DashboardDto>? result = null;

            if (User.IsInRole("Admin"))
            {
                result = await _dashboardService.GetAdminDashboardAsync();
            }
            else if (User.IsInRole("Vendor"))
            {
                result = await _dashboardService.GetVendorDashboardAsync();
            }

            if (result != null && result.StatusCode == 200)
            {
                Dashboard = result.Data;
            }
            else
            {
                ErrorMessage = result?.Message?? "Unable to fetch dashboard data";
            }
        }
    }
    //these code for testing
}    

