using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Common.Models;

namespace OrderManagement.Application.Features.Order.Queries.GetOrderById
{
    /// <summary>
    /// CQRS query for retrieving an order by its identifier
    /// </summary>
    /// <param name="Id">The order identifier</param>
    public record GetOrderByIdQuery(Guid Id) : IRequest<ServiceResponse<OrderDto?>>;
}
