using App2.Dtos;

namespace App2.services
{
    public class ProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductDto?> GetProduct()
        {
            return await _httpClient.GetFromJsonAsync<ProductDto>(
                "api/products/1");
        }
    }
}
