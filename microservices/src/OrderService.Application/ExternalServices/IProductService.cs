namespace OrderService.Application.ExternalServices;

public class ProductValidationResult
{
    public bool IsValid { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int AllowedQuantity { get; set; }
}

public interface IProductService
{
    Task<ProductValidationResult> ValidateAndReserveStockAsync(Guid productId, int requestedQuantity);
}
