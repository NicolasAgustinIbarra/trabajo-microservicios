using AutoMapper;
using Customers.Application.Commands;
using Customers.Application.Interfaces;
using Customers.Domain.Entities;
using MediatR;

namespace Customers.Application.Handlers
{
    public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, bool>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public UpdateCustomerHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id);
            if (customer is null) return false;

           
            _mapper.Map(request, customer);

            await _customerRepository.UpdateAsync(customer);
            return true;
        }
    }
}
