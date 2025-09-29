using Products.Application.Profiles;
using MediatR;

namespace Products.Application.Queries;

public class GetAllProductsQuery :IRequest<IEnumerable<ProductDto>>
{
}
