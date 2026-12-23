using System.Net.Http.Json;
using System.Text.Json;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class PackagingService : IPackagingService
    {
        private readonly HttpClient _client;

        private readonly string _endpoint = "api/Packaging";

        public PackagingService(
            IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory
                .CreateClient("SparePackagingSecureApi");
        }


        // ==========================================
        // GET DRAFTS
        // ==========================================

        public async Task<IEnumerable<PackagingDraftVm>> GetDraftsAsync()
        {
            using var response = await _client.GetAsync(
                $"{_endpoint}/GetDrafts");

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<
                    ApiResponse<IEnumerable<PackagingDraftVm>>>();

            return result?.Data
                ?? Enumerable.Empty<PackagingDraftVm>();
        }


        // ==========================================
        // GET PACKAGING BY ID
        // ==========================================

        public async Task<PackagingEntryVm?> GetByIdAsync(int id)
        {
            using var response = await _client.GetAsync(
                $"{_endpoint}/GetById/{id}");

            if (response.StatusCode ==
                System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<PackagingEntryVm>>();

            return result?.Data;
        }


        // ==========================================
        // SAVE DRAFT
        // ==========================================

        public async Task<int> SaveDraftAsync(
            PackagingEntryDto dto)
        {
            using var response = await _client.PostAsJsonAsync(
                $"{_endpoint}/SaveDraft",
                dto);

            ApiResponse<PackagingSaveResultVm>? result;

            try
            {
                result = await response.Content
                    .ReadFromJsonAsync<
                        ApiResponse<PackagingSaveResultVm>>();
            }
            catch (JsonException ex)
            {
                throw new HttpRequestException(
                    "Save Draft API returned an invalid response.",
                    ex,
                    response.StatusCode);
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    result?.Description ?? "Unable to save draft.",
                    null,
                    response.StatusCode);
            }

            if (result?.Data == null || result.Data.Id <= 0)
            {
                throw new InvalidOperationException(
                    "Draft ID was not returned by the API.");
            }

            return result.Data.Id;
        }


        // ==========================================
        // FINAL SUBMIT
        // ==========================================

        public async Task<int> FinalSubmitAsync(
            PackagingEntryDto dto)
        {
            using var response = await _client.PostAsJsonAsync(
                $"{_endpoint}/FinalSubmit",
                dto);

            ApiResponse<PackagingSaveResultVm>? result;

            try
            {
                result = await response.Content
                    .ReadFromJsonAsync<
                        ApiResponse<PackagingSaveResultVm>>();
            }
            catch (JsonException ex)
            {
                throw new HttpRequestException(
                    "Final Submit API returned an invalid response.",
                    ex,
                    response.StatusCode);
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    result?.Description
                    ?? "Unable to submit packaging document.",
                    null,
                    response.StatusCode);
            }

            if (result?.Data == null || result.Data.Id <= 0)
            {
                throw new InvalidOperationException(
                    "Packaging ID was not returned by the API.");
            }

            return result.Data.Id;
        }
    }
}