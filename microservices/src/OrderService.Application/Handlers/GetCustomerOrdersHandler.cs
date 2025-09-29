using MediatR;
using OrderService.Application.Dtos;
using OrderService.Application.Queries;
using OrderService.Application.Interfaces;

namespace OrderService.Application.Handlers;

public class GetCustomerOrdersHandler : IRequestHandler<GetCustomerOrdersQuery, List<OrderResponse>>
{
    private readonly IOrderRepository _repository;

    public GetCustomerOrdersHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderResponse>> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.GetByCustomerIdAsync(request.CustomerId);

        return orders.Select(o => new OrderResponse
        {
            Id = o.Id,
            Date = o.Date,
            CustomerId = o.CustomerId,
            CustomerName = o.CustomerName,
            Total = o.Total,
            Status = o.Status.ToString(),
            ShippingAddress = o.ShippingAddress,
            Items = o.OrderItems.Select(i => new OrderItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Description = i.Description,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                Subtotal = i.UnitPrice * i.Quantity
            }).ToList()
        }).ToList();
    }
}
