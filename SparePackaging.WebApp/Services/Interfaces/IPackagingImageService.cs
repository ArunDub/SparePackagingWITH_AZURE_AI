using SparePackaging.Application.ViewModels;

namespace SparePackaging.WebApp.Services.Interfaces
{
    public interface IPackagingImageService
    {
        Task<TemporaryImageVm> UploadTemporaryAsync(
            Stream fileStream,
            string fileName,
            int vendorItemId,
            string sectionKey,
            string imageType);

        Task<TemporaryImageContentVm?> GetTemporaryAsync(
            string uploadToken);

        Task<bool> RemoveTemporaryAsync(
            string uploadToken);
    }
}