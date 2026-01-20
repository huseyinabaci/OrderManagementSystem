using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Features.Order.Commands.CreateOrder;
using OrderManagement.Application.Features.Order.Queries.GetAllOrders;
using OrderManagement.Application.Features.Order.Queries.GetOrderById;
using MediatR;
using AutoMapper;
using OrderManagement.WebAPI.Models;
using OrderManagement.Common.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace OrderManagement.API.Controllers;

/// <summary>
/// Controller for order operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public OrdersController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates a new order
    /// </summary>
    /// <param name="createOrderRequest">Order details</param>
    /// <returns>Created order</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ServiceResponse<Guid>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ServiceResponse<Guid>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest createOrderRequest)
    {
        var orderDto = _mapper.Map<CreateOrderDto>(createOrderRequest);

        var command = new CreateOrderCommand(orderDto.ProductDetails, orderDto.Price);
        var result = await _mediator.Send(command);

        if (!result.IsSuccessful)
        {
            return BadRequest(result);
        }

        return Accepted(result);
    }

    /// <summary>
    /// Gets an order by ID
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Order details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ServiceResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceResponse<OrderDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id));

        if (!result.IsSuccessful)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Gets all orders
    /// </summary>
    /// <returns>List of orders</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ServiceResponse<IEnumerable<OrderDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOrders()
    {
        var result = await _mediator.Send(new GetAllOrdersQuery());
        
        if (!result.IsSuccessful)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }
}
