using SparePackaging.Application.Dtos;
using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class DashboardService : IDashboardService
    {
        private readonly HttpClient _client;

        public DashboardService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SparePackagingSecureApi");
        }

        public async Task<ApiResponse<DashboardDto>?>GetAdminDashboardAsync()
        {
            return await GetDashboardAsync("Admin");
        }

        public async Task<ApiResponse<DashboardDto>?>GetVendorDashboardAsync()
        {
            return await GetDashboardAsync("Vendor");
        }

        private async Task<ApiResponse<DashboardDto>?>GetDashboardAsync(string dashboardType)
        {
            var response = await _client.GetAsync($"api/Dashboard/{dashboardType}");

            return await response.Content.ReadFromJsonAsync<ApiResponse<DashboardDto>>();
        }
    }
}