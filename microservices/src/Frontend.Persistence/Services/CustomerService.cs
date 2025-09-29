using System.Net.Http.Json;
using Frontend.Domain.Entities;
using Frontend.Application.Interfaces;

namespace Frontend.Persistence.Services;

public class CustomerService : ICustomerService
{
    private readonly HttpClient _httpClient;

    public CustomerService(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IEnumerable<Customer>> GetCustomersAsync() =>
        await _httpClient.GetFromJsonAsync<IEnumerable<Customer>>("customers") ?? new List<Customer>();

    public async Task<Customer?> GetCustomerByIdAsync(Guid id) =>
        await _httpClient.GetFromJsonAsync<Customer>($"customers/{id}");

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        customer.RegisteredAt = DateTime.UtcNow;

        var response = await _httpClient.PostAsJsonAsync("customers", customer);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error creando cliente ({response.StatusCode}): {error}");
        }

        return await response.Content.ReadFromJsonAsync<Customer>() ?? customer;
    }

    public async Task UpdateCustomerAsync(Customer customer)
    {
        var response = await _httpClient.PutAsJsonAsync($"customers/{customer.Id}", customer);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error actualizando cliente ({response.StatusCode}): {error}");
        }
    }

    public async Task DeleteCustomerAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"customers/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error eliminando cliente ({response.StatusCode}): {error}");
        }
    }
}
