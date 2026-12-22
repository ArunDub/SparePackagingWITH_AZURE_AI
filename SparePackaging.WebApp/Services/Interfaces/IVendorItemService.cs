using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
namespace SparePackaging.WebApp.Services.Interfaces
{
    public interface IVendorItemService:IService<VendorItemDto,VendorItemVm>
    {
        Task<IEnumerable<VendorItemVm>> GetMyItemsAsync();

    }
}
