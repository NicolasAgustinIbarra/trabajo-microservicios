using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public OrdersController(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient();
        _config = config;
    }

    private string BaseUrl => _config["Services:Orders"];

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _httpClient.GetAsync(BaseUrl);
        return await ToActionResult(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var response = await _httpClient.GetAsync($"{BaseUrl}/{id}");
        return await ToActionResult(response);
    }

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
    {
        var response = await _httpClient.GetAsync($"{BaseUrl}/customer/{customerId}");
        return await ToActionResult(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest order)
    {
        var response = await _httpClient.PostAsJsonAsync(BaseUrl, order);
        return await ToActionResult(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrderRequest order)
    {
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", order);
        return await ToActionResult(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
        return await ToActionResult(response);
    }

    private async Task<IActionResult> ToActionResult(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return StatusCode((int)response.StatusCode, content);
    }
}
