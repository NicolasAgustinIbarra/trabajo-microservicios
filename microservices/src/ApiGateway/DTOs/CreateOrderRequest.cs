public class CreateOrderRequest
{
    public Guid CustomerId { get; set; }
    public List<OrderItemMinimalRequest> Items { get; set; } = new();
}