using AutoMapper;
using OrderService.Application.Dtos;
using OrderService.Domain.Entities;

namespace OrderService.Application.Profiles;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => src.UnitPrice * src.Quantity));
    }
}
