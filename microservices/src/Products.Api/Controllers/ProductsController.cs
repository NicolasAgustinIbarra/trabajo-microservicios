using AutoMapper;
using Products.Application.Commands;
using Products.Application.Interfaces;
using Products.Application.Profiles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Products.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IMediator mediator,
            IProductRepository productRepository,
            IMapper mapper,
            ILogger<ProductsController> logger)
        {
            _mediator = mediator;
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductSummaryDto>>> GetAll()
        {
            try
            {
                var products = await _productRepository.GetAllAsync();
                var productDtos = _mapper.Map<IEnumerable<ProductSummaryDto>>(products);
                return Ok(productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los productos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<ProductSummaryDto>>> GetAvailable()
        {
            try
            {
                var products = await _productRepository.GetAvailableProductsAsync();
                var productDtos = _mapper.Map<IEnumerable<ProductSummaryDto>>(products);
                return Ok(productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos disponibles");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(Guid id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Producto con ID {id} no encontrado");
                }

                var productDto = _mapper.Map<ProductDto>(product);
                return Ok(productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener producto por ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateProductCommand command)
        {
            try
            {
                var productId = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id = productId }, productId);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear producto");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear producto");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPut("{id}/stock")]
        public async Task<ActionResult> UpdateStock(Guid id, [FromBody] UpdateStockRequest request)
        {
            try
            {
                var exists = await _productRepository.ExistsAsync(id);
                if (!exists)
                {
                    return NotFound($"Producto con ID {id} no encontrado");
                }

                await _productRepository.UpdateStockAsync(id, request.Quantity);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error al actualizar stock del producto: {ProductId}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar stock del producto: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPut("{id}/stock/set")]
        public async Task<ActionResult> SetStock(Guid id, [FromBody] SetStockRequest request)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound($"Producto con ID {id} no encontrado");
                }

                product.SetStock(request.NewStock);
                await _productRepository.UpdateAsync(product);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error al establecer stock del producto: {ProductId}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al establecer stock del producto: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                var exists = await _productRepository.ExistsAsync(id);
                if (!exists)
                {
                    return NotFound($"Producto con ID {id} no encontrado");
                }

                await _productRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPost("validate-stock")]
        public async Task<IActionResult> ValidateStock([FromBody] ValidateStockRequest request)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product == null) return NotFound();

            var allowedQuantity = Math.Min(product.StockQuantity, request.Quantity);

            
            product.UpdateProduct(product.Name, product.Description, product.Price, product.StockQuantity - allowedQuantity);
            await _productRepository.UpdateAsync(product);

            return Ok(new
            {
                IsValid = allowedQuantity > 0,
                ProductName = product.Name,
                Description = product.Description,
                UnitPrice = product.Price,
                AllowedQuantity = allowedQuantity
            });
        }
    }
    public record ValidateStockRequest(Guid ProductId, int Quantity);
    
    public class UpdateStockRequest
    {
        public int Quantity { get; set; }
    }
    
    public class SetStockRequest
    {
        public int NewStock { get; set; }
    }
}