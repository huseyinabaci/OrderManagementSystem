using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OrderManagement.Application.Features.Order.Commands.CreateOrder;
using OrderManagement.Common.Helpers;
using OrderManagement.Domain.Abstractions.Repositories;
using OrderManagement.Domain.Entities;
using OrderManagement.Common.Models;
using Xunit;

namespace OrderManagement.Tests.Features.Orders
{
    /// <summary>
    /// Unit tests for the CreateOrderCommandHandler class.
    /// </summary>
    public class CreateOrderCommandHandlerTests
    {

        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<IServiceResponseHelper> _serviceResponseHelperMock;
        private readonly Mock<ILogger<CreateOrderCommandHandler>> _loggerMock;
        private readonly CreateOrderCommandHandler _handler;

        /// <summary>
        /// Initializes a new instance of the CreateOrderCommandHandlerTests class and sets up test dependencies.
        /// </summary>
        public CreateOrderCommandHandlerTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _serviceResponseHelperMock = new Mock<IServiceResponseHelper>();
            _loggerMock = new Mock<ILogger<CreateOrderCommandHandler>>();

            _serviceResponseHelperMock.Setup(x => x.SetSuccess(It.IsAny<Guid>()))
                .Returns((Guid data) => new OrderManagement.Common.Models.ServiceResponse<Guid>(data, true));

            _handler = new CreateOrderCommandHandler(
                _orderRepositoryMock.Object,
                _serviceResponseHelperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        /// <summary>
        /// Tests that Handle creates an order, adds an outbox message, saves changes, and returns success with the order ID.
        /// </summary>
        public async Task Handle_Should_CreateOrder_And_ReturnSuccess()
        {
            // Arrange
            var command = new CreateOrderCommand("Test Product", 99.99m);
            var orderId = Guid.NewGuid();

            _orderRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Order>()))
                .ReturnsAsync((Order order) =>
                {
                    order.Id = orderId;
                    return order;
                });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccessful.Should().BeTrue();
            result.Result.Should().Be(orderId);

            _orderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Once);
            _orderRepositoryMock.Verify(x => x.AddOutboxMessageAsync(It.IsAny<OutboxMessage>()), Times.Once);
            _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }
    }
}
