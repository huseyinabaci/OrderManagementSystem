using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Features.Order.Queries.GetOrderById;
using OrderManagement.Common.Helpers;
using OrderManagement.Common.Models;
using OrderManagement.Domain.Abstractions.Repositories;

namespace OrderManagement.Application.Features.Order.Queries.GetAllOrders
{
    /// <summary>
    /// CQRS query handler for retrieving all orders
    /// </summary>
    public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, ServiceResponse<IEnumerable<OrderDto>>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IServiceResponseHelper _serviceResponseHelper;
        private readonly ILogger<GetAllOrdersQuery> _logger;

        /// <summary>
        /// Initializes a new instance of the GetAllOrdersQueryHandler class
        /// </summary>
        /// <param name="orderRepository">Order repository for data access</param>
        /// <param name="mapper">AutoMapper instance for entity-DTO mapping</param>
        /// <param name="serviceResponseHelper">Helper for creating service responses</param>
        public GetAllOrdersQueryHandler(
            IOrderRepository orderRepository,
            IMapper mapper,
            IServiceResponseHelper serviceResponseHelper,
            ILogger<GetAllOrdersQuery> logger)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _serviceResponseHelper = serviceResponseHelper;
            _logger = logger;
        }

        /// <summary>
        /// Handles the GetAllOrdersQuery by retrieving all orders from the repository
        /// </summary>
        /// <param name="request">The get all orders query</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A service response containing the collection of order DTOs</returns>
        public async Task<ServiceResponse<IEnumerable<OrderDto>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
        {
            if (request is null)
            {
                _logger.LogError("GetAllOrdersQuery request is null");
                return _serviceResponseHelper.SetError<IEnumerable<OrderDto>>(null, "Request cannot be null");
            }

            var orders = await _orderRepository.GetAllAsync();

            if (orders is null || !orders.Any())
            {
                _logger.LogError("No orders found in the repository");
                return _serviceResponseHelper.SetError<IEnumerable<OrderDto>>(null,"No orders found");
            }

            var orderDtos = _mapper.Map<IEnumerable<OrderDto>>(orders);

            if (orderDtos is null || !orderDtos.Any())
            {
                _logger.LogError("Failed to map orders to OrderDto");
                return _serviceResponseHelper.SetError<IEnumerable<OrderDto>>(null, "Failed to map orders to DTOs");
            }

            return _serviceResponseHelper.SetSuccess(orderDtos);
        }
    }
}
