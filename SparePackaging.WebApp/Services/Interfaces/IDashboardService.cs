using SparePackaging.Application.Dtos;
using SparePackaging.WebApp.Models.Common;

namespace SparePackaging.WebApp.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<ApiResponse<DashboardDto>?> GetAdminDashboardAsync();

        Task<ApiResponse<DashboardDto>?> GetVendorDashboardAsync();
    }
}
