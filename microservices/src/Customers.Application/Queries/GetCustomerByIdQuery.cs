using Customers.Application.Profiles;
using MediatR;

namespace Customers.Application.Queries
{
    public class GetCustomerByIdQuery : IRequest<CustomerDto?>
    {
        public Guid Id { get; set; }
    }
}
