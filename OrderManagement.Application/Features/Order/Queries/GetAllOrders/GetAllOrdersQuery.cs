using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Common.Models;

namespace OrderManagement.Application.Features.Order.Queries.GetAllOrders
{
    /// <summary>
    /// CQRS query for retrieving all orders
    /// </summary>
    public record GetAllOrdersQuery : IRequest<ServiceResponse<IEnumerable<OrderDto>>>;
}
