using Microsoft.Extensions.Options;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using System.Text.Json;

namespace SparePackaging.Infrastructure.Services
{
    public class ImageStorageService : IImageStorageService
    {
        private readonly ImageStorageOptions _options;

        public ImageStorageService(IOptions<ImageStorageOptions> options)
        {
            _options = options.Value;
        }

        public async Task<TemporaryImageVm> UploadTemporaryAsync(
            Stream fileStream,
            string fileName,
            int vendorId,
            string userId,
            int vendorItemId,
            string sectionKey,
            string imageType,
            CancellationToken cancellationToken = default)
        {
            // 1. Validate basic information

            if (vendorId <= 0 || vendorItemId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("Invalid vendor information.");
            }

            if (imageType != "Packaging" && imageType != "EPR")
            {
                throw new ArgumentException("Invalid image type.");
            }

            // 2. Validate file extension

            fileName = Path.GetFileName(fileName.Replace('\\', '/'));

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                throw new ArgumentException("Only JPG, JPEG and PNG images are allowed.");
            }

            // 3. Read file and check maximum size

            using var memoryStream = new MemoryStream();

            var buffer = new byte[81920];

            int bytesRead;

            while ((bytesRead = await fileStream.ReadAsync(buffer.AsMemory(), cancellationToken)) > 0)
            {
                if (memoryStream.Length + bytesRead > _options.MaxFileSizeBytes)
                {
                    throw new ArgumentException("Image size exceeds the allowed limit.");
                }

                memoryStream.Write(buffer, 0, bytesRead);
            }

            var fileBytes = memoryStream.ToArray();

            if (fileBytes.Length == 0)
            {
                throw new ArgumentException("Image is empty.");
            }

            // 4. Validate file signature

            if (!IsValidImage(fileBytes, extension))
            {
                throw new ArgumentException("Invalid image content.");
            }

            // 5. Generate unique upload token

            var uploadToken = Guid.NewGuid().ToString("N");

            var expiresAtUtc = DateTime.UtcNow.AddHours(_options.TempExpiryHours);

            // 6. Create temporary folder

            if (string.IsNullOrWhiteSpace(_options.RootPath) || !Path.IsPathFullyQualified(_options.RootPath))
            {
                throw new InvalidOperationException("Invalid image storage path.");
            }

            var folderPath = Path.Combine(_options.RootPath, "Temp", uploadToken);

            Directory.CreateDirectory(folderPath);

            var storedFileName = "image" + extension;

            var filePath = Path.Combine(folderPath, storedFileName);

            // 7. Prepare temporary image metadata

            var metadata = new
            {
                UploadToken = uploadToken,
                VendorId = vendorId,
                UserId = userId,
                VendorItemId = vendorItemId,
                SectionKey = sectionKey,
                ImageType = imageType,
                FileName = fileName,
                StoredFileName = storedFileName,
                ExpiresAtUtc = expiresAtUtc
            };

            try
            {
                await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

                await File.WriteAllTextAsync(Path.Combine(folderPath, "metadata.json"), JsonSerializer.Serialize(metadata), cancellationToken);
            }
            catch
            {
                // Remove incomplete temporary upload

                try
                {
                    Directory.Delete(folderPath, true);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }

                throw;
            }

            // 8. Return response

            return new TemporaryImageVm
            {
                UploadToken = uploadToken,
                FileName = fileName,
                ImageType = imageType,
                ExpiresAtUtc = expiresAtUtc
            };
        }

        private bool IsValidImage(byte[] bytes, string extension)
        {
            if (extension == ".jpg" || extension == ".jpeg")
            {
                return bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF;
            }

            if (extension == ".png")
            {
                byte[] signature =
                {
                    137, 80, 78, 71,
                    13, 10, 26, 10
                };

                return bytes.Length >= 8 && bytes.Take(8).SequenceEqual(signature);
            }

            return false;
        }
        public async Task<TemporaryImageContentVm?> GetTemporaryAsync(
        string uploadToken,
        int vendorId,
        string userId,
        CancellationToken cancellationToken = default)
        {
            // 1. Verify image ownership and expiry

            var metadata = await GetOwnedMetadataAsync(
                uploadToken,
                vendorId,
                userId,
                cancellationToken);

            if (metadata == null)
            {
                return null;
            }

            // 2. Determine content type

            var contentType = metadata.StoredFileName switch
            {
                "image.jpg" => "image/jpeg",
                "image.jpeg" => "image/jpeg",
                "image.png" => "image/png",
                _ => null
            };

            if (contentType == null)
            {
                return null;
            }

            // 3. Get physical image path

            var filePath = Path.Combine(
                _options.RootPath,
                "Temp",
                metadata.UploadToken,
                metadata.StoredFileName);

            try
            {
                // 4. Read image

                var content = await File.ReadAllBytesAsync(
                    filePath,
                    cancellationToken);

                return new TemporaryImageContentVm
                {
                    Content = content,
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
        private async Task<TemporaryImageMetadata?> GetOwnedMetadataAsync(
        string uploadToken,
        int vendorId,
        string userId,
        CancellationToken cancellationToken)
        {
            // 1. Validate token format

            if (!Guid.TryParseExact(uploadToken, "N", out var token))
            {
                return null;
            }

            uploadToken = token.ToString("N");

            if (vendorId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            // 2. Validate storage configuration

            if (string.IsNullOrWhiteSpace(_options.RootPath) ||
                !Path.IsPathFullyQualified(_options.RootPath))
            {
                throw new InvalidOperationException(
                    "Invalid image storage path.");
            }

            // 3. Find metadata file

            var metadataPath = Path.Combine(
                _options.RootPath,
                "Temp",
                uploadToken,
                "metadata.json");

            try
            {
                // 4. Read metadata

                var json = await File.ReadAllTextAsync(
                    metadataPath,
                    cancellationToken);

                var metadata =
                    JsonSerializer.Deserialize<TemporaryImageMetadata>(json);

                // 5. Verify ownership and expiry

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
        public async Task<bool> RemoveTemporaryAsync(
    string uploadToken,
    int vendorId,
    string userId,
    CancellationToken cancellationToken = default)
        {
            // Verify image ownership

            var metadata = await GetOwnedMetadataAsync(
                uploadToken,
                vendorId,
                userId,
                cancellationToken);

            if (metadata == null)
            {
                return false;
            }

            var folderPath = Path.Combine(
                _options.RootPath,
                "Temp",
                metadata.UploadToken);

            // Delete temporary image and metadata

            if (!Directory.Exists(folderPath))
            {
                return false;
            }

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
    }
}