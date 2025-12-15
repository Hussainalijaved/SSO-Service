using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MasterAPI.Services
{
    
    public class ProductAggregationService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductAggregationService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<ProductDto>> GetAllProducts()
        {
            var client = _httpClientFactory.CreateClient("ProductAPI");

            return await client.GetFromJsonAsync<List<ProductDto>>("api/Product");

        } 


    }
}
