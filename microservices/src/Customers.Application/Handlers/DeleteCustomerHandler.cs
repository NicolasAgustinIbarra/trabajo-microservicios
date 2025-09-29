using Customers.Application.Commands;
using Customers.Application.Interfaces;
using MediatR;

namespace Customers.Application.Handlers
{
    public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand, bool>
    {
        private readonly ICustomerRepository _customerRepository;

        public DeleteCustomerHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id);
            if (customer is null) return false;

            await _customerRepository.DeleteAsync(request.Id);
            return true;
        }
    }
}
