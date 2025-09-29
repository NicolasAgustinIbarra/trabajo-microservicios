using MediatR;

namespace Products.Application.Commands;

public class DeleteProductCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
