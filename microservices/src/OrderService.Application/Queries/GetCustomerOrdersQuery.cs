using MediatR;
using OrderService.Application.Dtos;

namespace OrderService.Application.Queries;

public class GetCustomerOrdersQuery : IRequest<List<OrderResponse>>
{
    public Guid CustomerId { get; set; }

    public GetCustomerOrdersQuery(Guid customerId)
    {
        CustomerId = customerId;
    }
}
