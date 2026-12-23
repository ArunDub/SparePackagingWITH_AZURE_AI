using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class PackagingImageService : IPackagingImageService
    {
        private readonly HttpClient _client;

        private readonly string _endpoint = "api/Image";

        public PackagingImageService(
            IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory
                .CreateClient("SparePackagingSecureApi");
        }


        // ==========================================
        // UPLOAD TEMPORARY IMAGE
        // ==========================================

        public async Task<TemporaryImageVm> UploadTemporaryAsync(
            Stream fileStream,
            string fileName,
            int vendorItemId,
            string sectionKey,
            string imageType,
            int imageSequence)
        {
            using var formData = new MultipartFormDataContent();

            formData.Add(
                new StreamContent(fileStream),
                "File",
                fileName);

            formData.Add(
                new StringContent(vendorItemId.ToString()),
                "VendorItemId");

            formData.Add(
                new StringContent(sectionKey),
                "SectionKey");

            formData.Add(
                new StringContent(imageType),
                "ImageType");

            formData.Add(
                new StringContent(imageSequence.ToString()),
                "ImageSequence");

            using var response = await _client.PostAsync(
                $"{_endpoint}/UploadTemporary",
                formData);

            if (!response.IsSuccessStatusCode)
            {
                string message = "Image upload failed.";

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    try
                    {
                        var error = await response.Content
                            .ReadFromJsonAsync<ApiResponse<TemporaryImageVm>>();

                        message = error?.Description ?? message;
                    }
                    catch (JsonException)
                    {
                    }
                }

                throw new HttpRequestException(
                    message,
                    null,
                    response.StatusCode);
            }

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<TemporaryImageVm>>();

            return result?.Data
                ?? throw new InvalidOperationException(
                    "Upload response is empty.");
        }


        // ==========================================
        // GET TEMPORARY IMAGE
        // ==========================================

        public async Task<TemporaryImageContentVm?> GetTemporaryAsync(
            string uploadToken)
        {
            using var response = await _client.GetAsync(
                $"{_endpoint}/Preview/{Uri.EscapeDataString(uploadToken)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return new TemporaryImageContentVm
            {
                Content = await response.Content
                    .ReadAsByteArrayAsync(),

                ContentType = response.Content.Headers
                    .ContentType?.MediaType
                    ?? "application/octet-stream"
            };
        }


        // ==========================================
        // REMOVE TEMPORARY IMAGE
        // ==========================================

        public async Task<bool> RemoveTemporaryAsync(
            string uploadToken)
        {
            using var response = await _client.DeleteAsync(
                $"{_endpoint}/RemoveTemporary/{Uri.EscapeDataString(uploadToken)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();

            return true;
        }


        // ==========================================
        // GET SAVED DRAFT IMAGE
        // ==========================================

        public async Task<TemporaryImageContentVm?> GetSavedAsync(
            int documentId,
            int imageId)
        {
            using var response = await _client.GetAsync(
                $"api/Packaging/{documentId}/images/{imageId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return new TemporaryImageContentVm
            {
                Content = await response.Content
                    .ReadAsByteArrayAsync(),

                ContentType = response.Content.Headers
                    .ContentType?.MediaType
                    ?? "application/octet-stream"
            };
        }
    }
}