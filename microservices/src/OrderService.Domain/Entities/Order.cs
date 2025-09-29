using OrderService.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public DateTime Date { get; private set; } = DateTime.UtcNow;
    public decimal Total { get; private set; }
    public List<OrderItem> OrderItems { get; private set; } = new();
    public string ShippingAddress { get; private set; }
    public Guid CustomerId { get; private set; }
    public string CustomerName { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;


    private Order() { }

   public Order(Guid customerId, string customerName, string shippingAddress)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName));
        ShippingAddress = shippingAddress ?? throw new ArgumentNullException(nameof(shippingAddress));
        Date = DateTime.UtcNow;
        Total = 0;
        OrderItems = new List<OrderItem>();
        Status = OrderStatus.Pending;
    }

    public void AddOrderItem(OrderItem item)
    {
        OrderItems.Add(item);
        Total += item.UnitPrice * item.Quantity;
    }

    public void RemoveOrderItem(OrderItem item)
    {
        var existingItem = OrderItems.FirstOrDefault(i => i.Id == item.Id);
        if (existingItem != null)
        {
            OrderItems.Remove(existingItem);
            Total -= existingItem.UnitPrice * existingItem.Quantity;
        }
    }

    public void UpdateCustomerName(string name) => CustomerName = name;
    public void UpdateShippingAddress(string address) => ShippingAddress = address;
    public void UpdateStatus(OrderStatus status) => Status = status;
}