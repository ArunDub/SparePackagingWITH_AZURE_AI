using SparePackaging.Application.ViewModels;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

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
            int imageSequence,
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

        Task<PermanentImageVm> SaveDraftAsync(
            string uploadToken,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            byte imageSequence,
            CancellationToken cancellationToken = default);

        Task<PermanentImageVm> SavePermanentAsync(
            string uploadToken,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            byte imageSequence,
            CancellationToken cancellationToken = default);

        Task<TemporaryImageContentVm?> GetStoredAsync(
            string imagePath,
            CancellationToken cancellationToken = default);

        Task<string> CopyDraftToFinalAsync(
            string draftImagePath,
            CancellationToken cancellationToken = default);

        void RemoveStored(string imagePath);

        void RemovePermanent(string imagePath);
    }
}