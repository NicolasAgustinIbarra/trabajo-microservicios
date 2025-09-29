using MediatR;
using OrderService.Application.Profiles;
using OrderService.Application.Dtos;

namespace OrderService.Application.Queries;

public class GetOrderByIdQuery : IRequest<OrderDto>
{
    public Guid Id { get; set; }
}
