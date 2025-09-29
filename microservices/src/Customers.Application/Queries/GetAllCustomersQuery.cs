using Customers.Application.Profiles;
using MediatR;

namespace Customers.Application.Queries
{
    public class GetAllCustomersQuery : IRequest<IEnumerable<CustomerDto>>
    {
    }
}
