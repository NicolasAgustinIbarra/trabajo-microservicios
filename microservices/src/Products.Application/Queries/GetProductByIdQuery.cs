using Products.Application.Profiles;
using MediatR;

namespace Products.Application.Queries;

public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public Guid Id { get; set; }
}
