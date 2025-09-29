using MediatR;
using OrderService.Application.Profiles;
using OrderService.Application.Dtos;

public class GetAllOrdersQuery : IRequest<IEnumerable<OrderDto>> { }
