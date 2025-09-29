using MediatR;

namespace OrderService.Application.Commands;

public class DeleteOrderCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
