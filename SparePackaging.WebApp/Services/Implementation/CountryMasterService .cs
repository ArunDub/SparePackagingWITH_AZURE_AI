using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Services.Implementation
{
    public class CountryMasterService : ICountryMasterService
    {
        private readonly HttpClient _client;

        public CountryMasterService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SparePackagingSecureApi");
        }

        public async Task<IEnumerable<CountryMasterVm>> GetCountriesAsync()
        {
            var response = await _client.GetAsync("api/CountryMaster");

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<CountryMasterVm>>>();

            return result?.Data?? Enumerable.Empty<CountryMasterVm>();
        }
    }
}