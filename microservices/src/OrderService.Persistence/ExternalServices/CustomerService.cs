using System.Net.Http.Json;
using OrderService.Application.ExternalServices;

namespace OrderService.Persistence.ExternalServices;

public class CustomerService : ICustomerService
{
    private readonly HttpClient _httpClient;

    public CustomerService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    
     public async Task<CustomerDto?> GetCustomerByIdAsync(Guid customerId)
    {
        var response = await _httpClient.GetAsync($"/api/customers/{customerId}");
        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<CustomerDto>();
    }

    private class CustomerResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
