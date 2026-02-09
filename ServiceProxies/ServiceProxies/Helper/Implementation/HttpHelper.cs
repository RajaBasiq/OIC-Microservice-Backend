using ServiceProxies.Helper.Abstraction;
using System.Net.Http.Json;
using System.Text.Json;

namespace ServiceProxies.Helper.Implementation
{
    public class HttpHelper : IHttpHelper
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HttpHelper(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<T?> GetAsync<T>(string clientName, string url)
        {
            var client = _httpClientFactory.CreateClient(clientName);
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(
            string clientName,
            string url,
            TRequest data)
        {
            var client = _httpClientFactory.CreateClient(clientName);
            var response = await client.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task<string> DeleteAsync<T>(string clientName, string url)
        {
            var client = _httpClientFactory.CreateClient(clientName);
            var response = await client.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<string>();
        }
        public async Task<TResponse?> PutAsync<TRequest, TResponse>(string clientName, string url, TRequest data)
        {
            var client = _httpClientFactory.CreateClient(clientName);
            var id = ExtractIdFromUrl(url);
            if (id is null)
                throw new InvalidOperationException("No id found in URL");
            var response = await client.PutAsJsonAsync(url, data);
            if (!response.IsSuccessStatusCode)
            {
                return default;
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                return default;
            return await response.Content.ReadFromJsonAsync<TResponse>(
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        private static string? ExtractIdFromUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;
            var segments = url.TrimEnd('/').Split('/');
            return segments.LastOrDefault();
        }

    }
}
