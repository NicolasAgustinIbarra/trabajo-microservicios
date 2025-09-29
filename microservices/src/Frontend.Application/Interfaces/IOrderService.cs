using Frontend.Domain.Entities;

namespace Frontend.Application.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<Order>> GetOrdersByCustomerAsync(Guid customerId);
    Task<Order> CreateOrderAsync(Guid customerId, List<OrderItem> items);
}
