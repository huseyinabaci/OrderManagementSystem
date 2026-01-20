using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Events;
using OrderManagement.Common.Enums;
using OrderManagement.Common.Helpers;
using OrderManagement.Common.Models;
using OrderManagement.Domain.Abstractions.Repositories;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Features.Order.Commands.CreateOrder
{
    /// <summary>
    /// CQRS command handler for creating a new order
    /// </summary>
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ServiceResponse<Guid>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IServiceResponseHelper _serviceResponseHelper;
        private readonly ILogger<CreateOrderCommandHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the CreateOrderCommandHandler class
        /// </summary>
        /// <param name="orderRepository">Order repository for data access</param>
        /// <param name="messageProducer">Message producer for publishing events</param>
        /// <param name="serviceResponseHelper">Helper for creating service responses</param>
        /// <param name="logger">Logger instance for diagnostic messages</param>
        public CreateOrderCommandHandler(
            IOrderRepository orderRepository,
            IServiceResponseHelper serviceResponseHelper,
            ILogger<CreateOrderCommandHandler> logger)
        {
            _orderRepository = orderRepository;
            _serviceResponseHelper = serviceResponseHelper;
            _logger = logger;
        }

        /// <summary>
        /// Handles the CreateOrderCommand by creating a new order and publishing an event
        /// </summary>
        /// <param name="request">The create order command</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A service response containing the created order's identifier</returns>
        public async Task<ServiceResponse<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
            {
                _logger.LogError("CreateOrderCommandHandler: Handle - Request is null");
                return _serviceResponseHelper.SetError<Guid>(Guid.Empty,"Request cannot be null");
            }

            var order = new OrderManagement.Domain.Entities.Order
            {
                Id = Guid.NewGuid(),
                ProductDetails = request.ProductDetails,
                Price = request.Price,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            var createdOrder = await _orderRepository.AddAsync(order);

            var orderEvent = new OrderCreatedEvent
            {
                OrderId = createdOrder.Id,
                ProductDetails = createdOrder.ProductDetails,
                Price = createdOrder.Price,
                CreatedAt = createdOrder.CreatedAt
            };

            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = OrderManagement.Common.Constants.EventTypes.OrderCreated,
                Content = System.Text.Json.JsonSerializer.Serialize(orderEvent),
                CreatedAt = DateTime.UtcNow
            };

            await _orderRepository.AddOutboxMessageAsync(outboxMessage);
            await _orderRepository.SaveChangesAsync();

            return _serviceResponseHelper.SetSuccess(createdOrder.Id);

        }
    }
}
