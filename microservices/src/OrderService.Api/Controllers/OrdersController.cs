using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Commands;
using OrderService.Application.Profiles;
using OrderService.Application.Queries;
using OrderService.Application.Dtos;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrdersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderCommand command)
    {
        var order = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
    {
        var orders = await _mediator.Send(new GetAllOrdersQuery());
        return Ok(orders);
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<List<OrderResponse>>> GetCustomerOrders(Guid customerId)
    {
        var result = await _mediator.Send(new GetCustomerOrdersQuery(customerId));

        if (!result.Any())
            return NotFound($"No hay órdenes para el cliente {customerId}");

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery { Id = id });
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<OrderDto>> Update(Guid id, [FromBody] UpdateOrderCommand command)
    {
        if (id != command.Id) return BadRequest("ID mismatch");

        var updatedOrder = await _mediator.Send(command);
        return Ok(updatedOrder);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteOrderCommand { Id = id });
        if (!result) return NotFound();
        return NoContent();
    }
}
