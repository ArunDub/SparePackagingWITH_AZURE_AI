using SparePackaging.Application.ViewModels;

namespace SparePackaging.Application.IServices
{
    public interface IImageStorageService
    {
        Task<TemporaryImageVm> UploadTemporaryAsync(
            Stream fileStream,
            string fileName,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            CancellationToken cancellationToken = default);
        Task<TemporaryImageContentVm?> GetTemporaryAsync(
        string uploadToken,
        int vendorId,
        string userId,
        CancellationToken cancellationToken = default);

        Task<bool> RemoveTemporaryAsync(
        string uploadToken,
        int vendorId,
        string userId,
        CancellationToken cancellationToken = default);
    }
}