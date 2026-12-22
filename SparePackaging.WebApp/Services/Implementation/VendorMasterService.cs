using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class VendorMasterService : BaseService<VendorMasterDto, VendorMasterVm>,IVendorMasterService
    {
        public VendorMasterService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "api/VendorMaster")
        {
        }
    }
}