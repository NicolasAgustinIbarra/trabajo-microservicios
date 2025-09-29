using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public ProductsController(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClient = httpClientFactory.CreateClient();
        _config = config;
    }

    private string BaseUrl => _config["Services:Products"];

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

   [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest product)
    {
        var response = await _httpClient.PostAsJsonAsync(BaseUrl, product);
        return await ToActionResult(response);
    }

    [HttpPut("{id:guid}/stock")]
    public async Task<IActionResult> UpdateStock(Guid id, [FromBody] UpdateStockRequest request)
    {
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}/stock", request);
        return await ToActionResult(response);
    }


    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
        return await ToActionResult(response);
    }

    // [HttpPost("validate-stock")]
    // public async Task<IActionResult> ValidateStock([FromBody] object request)
    // {
    //     var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/validate-stock", request);
    //     return await ToActionResult(response);
    // }

    private async Task<IActionResult> ToActionResult(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return StatusCode((int)response.StatusCode, content);
    }
}


