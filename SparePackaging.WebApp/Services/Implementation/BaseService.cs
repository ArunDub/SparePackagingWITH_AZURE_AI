using SparePackaging.WebApp.Models.Common;
using SparePackaging.WebApp.Services.Interfaces;
namespace SparePackaging.WebApp.Services.Implementation
{
    public abstract class BaseService<TDto, TVm>: IService<TDto, TVm>
    {
        protected readonly HttpClient _client;
        protected readonly string _endpoint;

        protected BaseService(IHttpClientFactory httpClientFactory, string endpoint)
        {
            _client = httpClientFactory.CreateClient("SparePackagingSecureApi");

            _endpoint = endpoint;
        }       

        public async Task<bool> CreateAsync(TDto dto)
        {
            var response = await _client.PostAsJsonAsync(_endpoint, dto);

            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<TVm>> GetAllAsync()
        {
            var response = await _client.GetAsync(_endpoint);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<TVm>>>();

            return result?.Data ?? Enumerable.Empty<TVm>();
        }

        public async Task<TVm?> GetAsync(int id)
        {
            var response = await _client.GetAsync($"{_endpoint}/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return default;
            }

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<TVm>>();

            return result == null ? default : result.Data;
        }

        public async Task<bool> UpdateAsync(TDto dto)
        {
            var response = await _client.PutAsJsonAsync(_endpoint, dto);

            return response.IsSuccessStatusCode;
        }
        public async Task<int> CountAsync()
        {
            var response = await _client.GetAsync($"{_endpoint}/Count");

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();

            return result?.Data ?? 0;
        }
        public async Task<int> CountAsync(string queryString)
        {
            var response = await _client.GetAsync($"{_endpoint}/Count?{queryString}");

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();

            return result?.Data ?? 0;
        }
    }
}
