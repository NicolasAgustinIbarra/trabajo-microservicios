using AutoMapper;
using MediatR;
using OrderService.Application.Interfaces;
using OrderService.Application.Profiles;
using OrderService.Application.Queries;
using OrderService.Application.Dtos;

namespace OrderService.Application.Handlers;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;

    public GetOrderByIdHandler(IOrderRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id);
        return order == null ? null : _mapper.Map<OrderDto>(order);
    }
}
