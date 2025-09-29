using AutoMapper;
using Products.Application.Commands;
using Products.Application.Interfaces;
using Products.Domain.Entities;
using MediatR;

namespace Products.Application.Handlers
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CreateProductHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            
            var nameExists = await _productRepository.NameExistsAsync(request.Name);
            if (nameExists)
            {
                throw new InvalidOperationException($"Ya existe un producto con el nombre: {request.Name}");
            }

            
            var product = _mapper.Map<Product>(request);
            
            
            var createdProduct = await _productRepository.AddAsync(product);
            
            return createdProduct.Id;
        }
    }
}