using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
namespace SparePackaging.Application.IServices
{
    public interface IPackagingService
    {
        Task<int> SaveDraftAsync(PackagingEntryDto dto, int vendorId, string userId);

        Task<PackagingEntryVm?> GetByIdAsync(int id, int vendorId);
        Task<List<PackagingDraftVm>> GetDraftsAsync(int vendorId);
        Task<int> FinalSubmitAsync(PackagingEntryDto dto,int vendorId,string userId);
        Task<TemporaryImageContentVm?> GetDraftImageAsync(int documentId,int imageId,int vendorId);
        Task<List<PackagingSubmittedVm>> GetSubmittedAsync(int vendorId);
    }
}
