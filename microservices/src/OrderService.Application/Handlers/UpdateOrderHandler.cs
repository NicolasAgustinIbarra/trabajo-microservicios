using AutoMapper;
using MediatR;
using OrderService.Application.Commands;
using OrderService.Application.Interfaces;
using OrderService.Application.Profiles;
using OrderService.Domain.Entities;
using OrderService.Application.Dtos;

namespace OrderService.Application.Handlers;

public class UpdateOrderHandler : IRequestHandler<UpdateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;

    public UpdateOrderHandler(IOrderRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

   
   public async Task<OrderDto> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id);
        if (order == null)
            throw new KeyNotFoundException($"Order with ID {request.Id} not found");

        // Usamos métodos controlados
        order.UpdateCustomerName(request.CustomerName);
        order.UpdateShippingAddress(request.ShippingAddress
        );

        if (Enum.TryParse<OrderStatus>(request.Status, out var status))
            order.UpdateStatus(status);

        await _repository.UpdateAsync(order);

        return _mapper.Map<OrderDto>(order);
    }

}
