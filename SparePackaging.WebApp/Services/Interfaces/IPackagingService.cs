using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;

namespace SparePackaging.WebApp.Services.Interfaces
{
    public interface IPackagingService
    {
        Task<IEnumerable<PackagingDraftVm>> GetDraftsAsync();

        Task<PackagingEntryVm?> GetByIdAsync(int id);

        Task<int> SaveDraftAsync(PackagingEntryDto dto);

        Task<int> FinalSubmitAsync(PackagingEntryDto dto);
    }
}