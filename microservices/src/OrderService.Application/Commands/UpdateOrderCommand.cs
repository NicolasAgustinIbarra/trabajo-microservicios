using MediatR;
using OrderService.Application.Profiles;
using OrderService.Application.Dtos;

namespace OrderService.Application.Commands;

public class UpdateOrderCommand : IRequest<OrderDto>
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
}
