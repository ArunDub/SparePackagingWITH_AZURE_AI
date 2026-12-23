using Microsoft.Extensions.Options;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SparePackaging.Infrastructure.Services
{
    public class ImageStorageService : IImageStorageService
    {
        private readonly ImageStorageOptions _options;

        public ImageStorageService(
            IOptions<ImageStorageOptions> options)
        {
            _options = options.Value;
        }

        // ==========================================
        // UPLOAD TEMPORARY IMAGE
        // ==========================================

        public async Task<TemporaryImageVm> UploadTemporaryAsync(
            Stream fileStream,
            string fileName,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            int imageSequence,
            CancellationToken cancellationToken = default)
        {
            if (vendorId <= 0 ||
                vendorItemId <= 0 ||
                string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException(
                    "Invalid vendor information.");
            }

            if (imageType != "Packaging" &&
                imageType != "EPR")
            {
                throw new ArgumentException(
                    "Invalid image type.");
            }

            if (imageSequence < 1 || imageSequence > 3)
            {
                throw new ArgumentException(
                    "Invalid image sequence.");
            }

            fileName = Path.GetFileName(
                fileName.Replace('\\', '/'));

            var extension = Path.GetExtension(fileName)
                .ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                throw new ArgumentException(
                    "Only JPG, JPEG and PNG images are allowed.");
            }

            using var memoryStream = new MemoryStream();

            var buffer = new byte[81920];

            int bytesRead;

            while ((bytesRead = await fileStream.ReadAsync(
                buffer.AsMemory(), cancellationToken)) > 0)
            {
                if (memoryStream.Length + bytesRead >
                    _options.MaxFileSizeBytes)
                {
                    throw new ArgumentException(
                        "Image size exceeds the allowed limit.");
                }

                memoryStream.Write(buffer, 0, bytesRead);
            }

            var fileBytes = memoryStream.ToArray();

            if (fileBytes.Length == 0)
            {
                throw new ArgumentException("Image is empty.");
            }

            if (!IsValidImage(fileBytes, extension))
            {
                throw new ArgumentException(
                    "Invalid image content.");
            }

            ValidateStoragePath();

            var uploadToken = Guid.NewGuid().ToString("N");

            var expiresAtUtc = DateTime.UtcNow
                .AddHours(_options.TempExpiryHours);

            var folderPath = Path.Combine(
                _options.RootPath,
                "Temp",
                uploadToken);

            Directory.CreateDirectory(folderPath);

            var storedFileName = "image" + extension;

            var filePath = Path.Combine(
                folderPath, storedFileName);

            var metadata = new
            {
                UploadToken = uploadToken,
                VendorId = vendorId,
                UserId = userId,
                VendorItemId = vendorItemId,
                SectionKey = sectionKey,
                ImageType = imageType,
                ImageSequence = imageSequence,
                FileName = fileName,
                StoredFileName = storedFileName,
                ExpiresAtUtc = expiresAtUtc
            };

            try
            {
                await File.WriteAllBytesAsync(
                    filePath,
                    fileBytes,
                    cancellationToken);

                await File.WriteAllTextAsync(
                    Path.Combine(folderPath, "metadata.json"),
                    JsonSerializer.Serialize(metadata),
                    cancellationToken);
            }
            catch
            {
                CleanupIncompleteFolder(folderPath);
                throw;
            }

            return new TemporaryImageVm
            {
                UploadToken = uploadToken,
                FileName = fileName,
                ImageType = imageType,
                ImageSequence = imageSequence,
                ExpiresAtUtc = expiresAtUtc
            };
        }


        private bool IsValidImage(
            byte[] bytes,
            string extension)
        {
            if (extension == ".jpg" ||
                extension == ".jpeg")
            {
                return bytes.Length >= 3 &&
                       bytes[0] == 0xFF &&
                       bytes[1] == 0xD8 &&
                       bytes[2] == 0xFF;
            }

            if (extension == ".png")
            {
                byte[] signature =
                {
                    137, 80, 78, 71,
                    13, 10, 26, 10
                };

                return bytes.Length >= 8 &&
                    bytes.Take(8).SequenceEqual(signature);
            }

            return false;
        }


        // ==========================================
        // PREVIEW TEMPORARY IMAGE
        // ==========================================

        public async Task<TemporaryImageContentVm?> GetTemporaryAsync(
            string uploadToken,
            int vendorId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var metadata = await GetOwnedMetadataAsync(
                uploadToken,
                vendorId,
                userId,
                cancellationToken);

            if (metadata == null)
                return null;

            var contentType = metadata.StoredFileName switch
            {
                "image.jpg" => "image/jpeg",
                "image.jpeg" => "image/jpeg",
                "image.png" => "image/png",
                _ => null
            };

            if (contentType == null)
                return null;

            var filePath = Path.Combine(
                _options.RootPath,
                "Temp",
                metadata.UploadToken,
                metadata.StoredFileName);

            return await ReadImageAsync(
                filePath,
                contentType,
                cancellationToken);
        }


        // ==========================================
        // VERIFY TEMPORARY IMAGE OWNERSHIP
        // ==========================================

        private async Task<TemporaryImageMetadata?>
            GetOwnedMetadataAsync(
                string uploadToken,
                int vendorId,
                string userId,
                CancellationToken cancellationToken)
        {
            if (!Guid.TryParseExact(
                uploadToken, "N", out var token))
            {
                return null;
            }

            uploadToken = token.ToString("N");

            if (vendorId <= 0 ||
                string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            ValidateStoragePath();

            var metadataPath = Path.Combine(
                _options.RootPath,
                "Temp",
                uploadToken,
                "metadata.json");

            try
            {
                var json = await File.ReadAllTextAsync(
                    metadataPath,
                    cancellationToken);

                var metadata =
                    JsonSerializer.Deserialize
                        <TemporaryImageMetadata>(json);

                if (metadata == null ||
                    metadata.UploadToken != uploadToken ||
                    metadata.VendorId != vendorId ||
                    metadata.UserId != userId ||
                    metadata.ExpiresAtUtc <= DateTime.UtcNow)
                {
                    return null;
                }

                return metadata;
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
            catch (JsonException)
            {
                return null;
            }
        }


        // ==========================================
        // REMOVE TEMPORARY IMAGE
        // ==========================================

        public async Task<bool> RemoveTemporaryAsync(
            string uploadToken,
            int vendorId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var metadata = await GetOwnedMetadataAsync(
                uploadToken,
                vendorId,
                userId,
                cancellationToken);

            if (metadata == null)
                return false;

            var folderPath = Path.Combine(
                _options.RootPath,
                "Temp",
                metadata.UploadToken);

            if (!Directory.Exists(folderPath))
                return false;

            try
            {
                Directory.Delete(folderPath, true);
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                return false;
            }
        }


        // ==========================================
        // SAVE DRAFT IMAGE
        // ==========================================

        public Task<PermanentImageVm> SaveDraftAsync(
            string uploadToken,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            byte imageSequence,
            CancellationToken cancellationToken = default)
        {
            return SaveStoredAsync(
                uploadToken,
                vendorId,
                userId,
                vendorItemId,
                sectionKey,
                imageType,
                imageSequence,
                "Draft",
                cancellationToken);
        }


        // ==========================================
        // SAVE FINAL IMAGE
        // ==========================================

        public Task<PermanentImageVm> SavePermanentAsync(
            string uploadToken,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            byte imageSequence,
            CancellationToken cancellationToken = default)
        {
            return SaveStoredAsync(
                uploadToken,
                vendorId,
                userId,
                vendorItemId,
                sectionKey,
                imageType,
                imageSequence,
                "Final",
                cancellationToken);
        }


        // ==========================================
        // COMMON STORED IMAGE FUNCTION
        // ==========================================

        private async Task<PermanentImageVm> SaveStoredAsync(
            string uploadToken,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            byte imageSequence,
            string storageFolder,
            CancellationToken cancellationToken = default)
        {
            if (storageFolder != "Draft" &&
                storageFolder != "Final")
            {
                throw new ArgumentException(
                    "Invalid storage folder.");
            }

            var metadata = await GetOwnedMetadataAsync(
                uploadToken,
                vendorId,
                userId,
                cancellationToken);

            if (metadata == null)
            {
                throw new ArgumentException(
                    "Image is invalid or expired.");
            }

            if (metadata.VendorItemId != vendorItemId ||
                metadata.SectionKey != sectionKey ||
                metadata.ImageType != imageType ||
                metadata.ImageSequence != imageSequence)
            {
                throw new ArgumentException(
                    "Uploaded image does not belong to this packaging section.");
            }

            ValidateStoredFileName(metadata.StoredFileName);

            var sourcePath = Path.Combine(
                _options.RootPath,
                "Temp",
                metadata.UploadToken,
                metadata.StoredFileName);

            if (!File.Exists(sourcePath))
            {
                throw new ArgumentException(
                    "Temporary image file not found.");
            }

            var permanentToken =
                Guid.NewGuid().ToString("N");

            var permanentFolder = Path.Combine(
                _options.RootPath,
                storageFolder,
                permanentToken);

            Directory.CreateDirectory(permanentFolder);

            var destinationPath = Path.Combine(
                permanentFolder,
                metadata.StoredFileName);

            try
            {
                await CopyImageAsync(
                    sourcePath,
                    destinationPath,
                    cancellationToken);

                return new PermanentImageVm
                {
                    FileName = metadata.FileName,

                    ImagePath =
                        $"{storageFolder}/{permanentToken}/{metadata.StoredFileName}",

                    ImageType = metadata.ImageType,

                    ImageSequence =
                        checked((byte)metadata.ImageSequence)
                };
            }
            catch
            {
                CleanupIncompleteFolder(permanentFolder);
                throw;
            }
        }


        // ==========================================
        // COPY SAVED DRAFT IMAGE TO FINAL
        // ==========================================

        public async Task<string> CopyDraftToFinalAsync(
            string draftImagePath,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(draftImagePath) ||
                !draftImagePath.StartsWith(
                    "Draft/", StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Invalid draft image path.");
            }

            var sourcePath =
                ResolveStoredPath(draftImagePath);

            var fileName = Path.GetFileName(sourcePath);

            var token = Guid.NewGuid().ToString("N");

            var finalFolder = Path.Combine(
                _options.RootPath,
                "Final",
                token);

            Directory.CreateDirectory(finalFolder);

            try
            {
                await CopyImageAsync(
                    sourcePath,
                    Path.Combine(finalFolder, fileName),
                    cancellationToken);

                return $"Final/{token}/{fileName}";
            }
            catch
            {
                CleanupIncompleteFolder(finalFolder);
                throw;
            }
        }


        // ==========================================
        // PREVIEW SAVED IMAGE
        // ==========================================

        public async Task<TemporaryImageContentVm?> GetStoredAsync(
            string imagePath,
            CancellationToken cancellationToken = default)
        {
            var filePath = ResolveStoredPath(imagePath);

            var contentType =
                Path.GetExtension(filePath) switch
                {
                    ".jpg" => "image/jpeg",
                    ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    _ => throw new ArgumentException(
                        "Invalid image type.")
                };

            return await ReadImageAsync(
                filePath,
                contentType,
                cancellationToken);
        }


        // ==========================================
        // REMOVE SAVED IMAGE
        // ==========================================

        public void RemoveStored(string imagePath)
        {
            var filePath = ResolveStoredPath(imagePath);

            var folderPath =
                Path.GetDirectoryName(filePath)!;

            if (!Directory.Exists(folderPath))
                return;

            try
            {
                File.Delete(filePath);

                Directory.Delete(folderPath, false);
            }
            catch (DirectoryNotFoundException)
            {
                // Already removed.
            }
        }


        public void RemovePermanent(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) ||
                !imagePath.StartsWith(
                    "Final/", StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Invalid permanent image path.");
            }

            RemoveStored(imagePath);
        }


        // ==========================================
        // COMMON PRIVATE HELPERS
        // ==========================================

        private string ResolveStoredPath(string imagePath)
        {
            ValidateStoragePath();

            if (string.IsNullOrWhiteSpace(imagePath))
            {
                throw new ArgumentException(
                    "Invalid image path.");
            }

            var parts = imagePath.Split('/');

            if (parts.Length != 3 ||
                (parts[0] != "Draft" &&
                 parts[0] != "Final") ||
                !Guid.TryParseExact(
                    parts[1], "N", out var token))
            {
                throw new ArgumentException(
                    "Invalid image path.");
            }

            ValidateStoredFileName(parts[2]);

            return Path.Combine(
                _options.RootPath,
                parts[0],
                token.ToString("N"),
                parts[2]);
        }


        private void ValidateStoragePath()
        {
            if (string.IsNullOrWhiteSpace(_options.RootPath) ||
                !Path.IsPathFullyQualified(_options.RootPath))
            {
                throw new InvalidOperationException(
                    "Invalid image storage path.");
            }
        }


        private void ValidateStoredFileName(string fileName)
        {
            if (fileName != "image.jpg" &&
                fileName != "image.jpeg" &&
                fileName != "image.png")
            {
                throw new ArgumentException(
                    "Invalid stored image file.");
            }
        }


        private async Task<TemporaryImageContentVm?> ReadImageAsync(
            string filePath,
            string contentType,
            CancellationToken cancellationToken)
        {
            try
            {
                return new TemporaryImageContentVm
                {
                    Content = await File.ReadAllBytesAsync(
                        filePath,
                        cancellationToken),

                    ContentType = contentType
                };
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
        }


        private async Task CopyImageAsync(
            string sourcePath,
            string destinationPath,
            CancellationToken cancellationToken)
        {
            await using var source = new FileStream(
                sourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                useAsync: true);

            await using var destination = new FileStream(
                destinationPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                useAsync: true);

            await source.CopyToAsync(
                destination,
                cancellationToken);
        }


        private void CleanupIncompleteFolder(
            string folderPath)
        {
            try
            {
                if (Directory.Exists(folderPath))
                    Directory.Delete(folderPath, true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}