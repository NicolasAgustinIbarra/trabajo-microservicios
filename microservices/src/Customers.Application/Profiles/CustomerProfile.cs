using AutoMapper;
using Customers.Domain.Entities;
using Customers.Application.Commands;

namespace Customers.Application.Profiles
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            
            CreateMap<CreateCustomerCommand, Customer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => DateTime.UtcNow));

           
            CreateMap<UpdateCustomerCommand, Customer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) 
                .ForMember(dest => dest.RegistrationDate, opt => opt.Ignore()); 

         
            CreateMap<Customer, CustomerDto>();
        }
    }
}