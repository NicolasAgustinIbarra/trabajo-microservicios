using AutoMapper;
using MediatR;
using OrderService.Application.Commands;
using OrderService.Application.Dtos;
using OrderService.Application.ExternalServices;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;
using OrderService.Application.Exceptions;

namespace OrderService.Application.Handlers;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerService _customerService;
    private readonly IProductService _productService;
    private readonly IMapper _mapper;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        ICustomerService customerService,
        IProductService productService,
        IMapper mapper)
    {
        _orderRepository = orderRepository;
        _customerService = customerService;
        _productService = productService;
        _mapper = mapper;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetCustomerByIdAsync(request.CustomerId);
        if (customer is null) throw new InvalidOperationException("Customer no encontrado");

        var order = new Order(customer.Id, customer.Name, customer.Address);

        var warnings = new List<string>();
      
        foreach (var item in request.Items)
        {
            var result = await _productService.ValidateAndReserveStockAsync(item.ProductId, item.Quantity);

            
            if (!result.IsValid || result.AllowedQuantity == 0)
                throw new BusinessException($"No hay stock disponible para el producto '{result.ProductName}'.");

            
            if (result.AllowedQuantity < item.Quantity)
                throw new BusinessException($"No hay stock suficiente para realizar la compra del producto '{result.ProductName}'. Stock disponible: {result.AllowedQuantity}");

        
            var orderItem = new OrderItem(
                item.ProductId,
                result.ProductName,
                result.Description,
                result.UnitPrice,
                item.Quantity
            );

            order.AddOrderItem(orderItem);
        }

      
        var createdOrder = await _orderRepository.AddAsync(order);

   
        var orderDto = _mapper.Map<OrderDto>(createdOrder);
        orderDto.Warnings = warnings;

        return orderDto;
    }
}
