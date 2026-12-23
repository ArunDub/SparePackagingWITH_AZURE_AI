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
            string imageType,
            int imageSequence);

        Task<TemporaryImageContentVm?> GetTemporaryAsync(
            string uploadToken);

        Task<bool> RemoveTemporaryAsync(
            string uploadToken);

        // Preview Saved Draft Image
        Task<TemporaryImageContentVm?> GetSavedAsync(
            int documentId,
            int imageId);
    }
}