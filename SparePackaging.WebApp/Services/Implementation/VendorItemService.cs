using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class VendorItemService : BaseService<VendorItemDto, VendorItemVm>,IVendorItemService
    {
        public VendorItemService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "api/VendorItem")
        {
        }

        public async Task<IEnumerable<VendorItemVm>> GetMyItemsAsync()
        {
            var response = await _client.GetAsync($"{_endpoint}/MyItems");

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<VendorItemVm>>>();

            return result?.Data ?? Enumerable.Empty<VendorItemVm>();
        }
        
    }
}

