using System.Net.Http.Json;
using OrdersSevice.Models;

namespace OrdersSevice.Services
{
    public class ProductApiClient
    {
        private readonly HttpClient _client;

        public ProductApiClient(HttpClient client)
        {
            _client = client;
        }


        public async Task<ProductDto?> GetProductByIdAsync(int productId)
        {
            var response = await _client.GetAsync($"/api/Products/{productId}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
    }
}
