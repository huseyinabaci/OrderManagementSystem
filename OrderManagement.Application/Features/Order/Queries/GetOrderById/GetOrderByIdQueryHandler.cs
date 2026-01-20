using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Features.Order.Commands.CreateOrder;
using OrderManagement.Common.Helpers;
using OrderManagement.Common.Models;
using OrderManagement.Domain.Abstractions.Repositories;

namespace OrderManagement.Application.Features.Order.Queries.GetOrderById
{
    /// <summary>
    /// CQRS query handler for retrieving an order by its identifier
    /// </summary>
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, ServiceResponse<OrderDto?>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IServiceResponseHelper _serviceResponseHelper;
        private readonly ILogger<GetOrderByIdQuery> _logger;

        /// <summary>
        /// Initializes a new instance of the GetOrderByIdQueryHandler class
        /// </summary>
        /// <param name="orderRepository">Order repository for data access</param>
        /// <param name="mapper">AutoMapper instance for entity-DTO mapping</param>
        /// <param name="serviceResponseHelper">Helper for creating service responses</param>
        public GetOrderByIdQueryHandler(
            IOrderRepository orderRepository,
            IMapper mapper,
            IServiceResponseHelper serviceResponseHelper,
            ILogger<GetOrderByIdQuery> logger)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _serviceResponseHelper = serviceResponseHelper;
            _logger = logger;
        }

        /// <summary>
        /// Handles the GetOrderByIdQuery by retrieving the order from the repository
        /// </summary>
        /// <param name="request">The get order by id query</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A service response containing the order DTO if found</returns>
        public async Task<ServiceResponse<OrderDto?>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            if (request is null)
            {
                _logger.LogError("GetOrderByIdQuery request is null");
                return _serviceResponseHelper.SetError<OrderDto?>(null, "Request cannot be null", 400);
            }

            var order = await _orderRepository.GetByIdAsync(request.Id);

            if (order is null)
            {
                _logger.LogError("Order with id {OrderId} not found", request.Id);
                return _serviceResponseHelper.SetError<OrderDto?>(null, $"Order with id {request.Id} not found", 404);
            }

            var orderDto = _mapper.Map<OrderDto>(order);
            return _serviceResponseHelper.SetSuccess<OrderDto?>(orderDto);
        }
    }
}
