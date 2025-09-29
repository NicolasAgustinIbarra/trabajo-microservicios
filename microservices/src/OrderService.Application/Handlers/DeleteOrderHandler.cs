using MediatR;
using OrderService.Application.Commands;
using OrderService.Application.Interfaces;

namespace OrderService.Application.Handlers;

public class DeleteOrderHandler : IRequestHandler<DeleteOrderCommand, bool>
{
    private readonly IOrderRepository _repository;

    public DeleteOrderHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id);
        if (order == null) return false;

        await _repository.DeleteAsync(request.Id);
        return true;
    }
}
