using System.Net.Http.Json;
using Frontend.Domain.Entities;
using Frontend.Application.Interfaces;

namespace Frontend.Persistence.Services;

public class OrderService : IOrderService
{
    private readonly HttpClient _httpClient;

    public OrderService(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IEnumerable<Order>> GetOrdersByCustomerAsync(Guid customerId) =>
        await _httpClient.GetFromJsonAsync<IEnumerable<Order>>($"orders/customer/{customerId}") ?? new List<Order>();

    public async Task<Order> CreateOrderAsync(Guid customerId, List<OrderItem> items)
    {
        var payload = new
        {
            customerId,
            items = items.Select(i => new { productId = i.ProductId, quantity = i.Quantity }).ToList()
        };

        var response = await _httpClient.PostAsJsonAsync("orders", payload);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error creando orden ({response.StatusCode}): {error}");
        }

        return await response.Content.ReadFromJsonAsync<Order>() ?? new Order();
    }
}
