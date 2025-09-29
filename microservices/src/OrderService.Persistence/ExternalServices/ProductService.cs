using System.Net.Http.Json;
using OrderService.Application.ExternalServices;

namespace OrderService.Persistence.ExternalServices;

public class ProductService : IProductService
{
    private readonly HttpClient _httpClient;

    public ProductService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProductValidationResult> ValidateAndReserveStockAsync(Guid productId, int requestedQuantity)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/products/validate-stock", 
            new { productId, quantity = requestedQuantity });

        if (!response.IsSuccessStatusCode)
        {
            return new ProductValidationResult { IsValid = false };
        }

        return await response.Content.ReadFromJsonAsync<ProductValidationResult>() 
               ?? new ProductValidationResult { IsValid = false };
    }
}
