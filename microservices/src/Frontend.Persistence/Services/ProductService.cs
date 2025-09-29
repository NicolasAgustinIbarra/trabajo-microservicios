using System.Net.Http.Json;
using Frontend.Domain.Entities;
using Frontend.Application.Interfaces;

namespace Frontend.Persistence.Services;

public class ProductService : IProductService
{
    private readonly HttpClient _httpClient;

    public ProductService(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IEnumerable<Product>> GetProductsAsync() =>
        await _httpClient.GetFromJsonAsync<IEnumerable<Product>>("products") ?? new List<Product>();

    public async Task<Product?> GetProductByIdAsync(Guid id) =>
        await _httpClient.GetFromJsonAsync<Product>($"products/{id}");
}
