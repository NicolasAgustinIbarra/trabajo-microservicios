using AutoMapper;
using Customers.Application.Commands;
using Customers.Application.Interfaces;
using Customers.Domain.Entities;
using MediatR;

namespace Customers.Application.Handlers
{
    public class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CreateCustomerHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            
            var emailExists = await _customerRepository.EmailExistsAsync(request.Email);
            if (emailExists)
            {
                throw new InvalidOperationException($"Ya existe un cliente con el email: {request.Email}");
            }

            
            var customer = _mapper.Map<Customer>(request);
            
            
            var createdCustomer = await _customerRepository.AddAsync(customer);
            
            return createdCustomer.Id;
        }
    }
}