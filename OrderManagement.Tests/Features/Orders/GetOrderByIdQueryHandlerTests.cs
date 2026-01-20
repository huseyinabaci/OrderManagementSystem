using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OrderManagement.Application.Features.Order.Queries.GetOrderById;
using OrderManagement.Common.Helpers;
using OrderManagement.Domain.Abstractions.Repositories;
using OrderManagement.Domain.Entities;
using Xunit;
using System.Threading.Tasks;

namespace OrderManagement.Tests.Features.Orders
{
    /// <summary>
    /// Unit tests for the GetOrderByIdQueryHandler class.
    /// </summary>
    public class GetOrderByIdQueryHandlerTests
    {
        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<AutoMapper.IMapper> _mapperMock;
        private readonly Mock<IServiceResponseHelper> _serviceResponseHelperMock;
        private readonly Mock<ILogger<GetOrderByIdQuery>> _loggerMock;
        private readonly GetOrderByIdQueryHandler _handler;

        /// <summary>
        /// Initializes a new instance of the GetOrderByIdQueryHandlerTests class and sets up test dependencies.
        /// </summary>
        public GetOrderByIdQueryHandlerTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _mapperMock = new Mock<AutoMapper.IMapper>();
            _serviceResponseHelperMock = new Mock<IServiceResponseHelper>();
            _loggerMock = new Mock<ILogger<GetOrderByIdQuery>>();

            _serviceResponseHelperMock.Setup(x => x.SetSuccess<Application.DTOs.OrderDto?>(It.IsAny<Application.DTOs.OrderDto?>()))
                .Returns((Application.DTOs.OrderDto? data) => new OrderManagement.Common.Models.ServiceResponse<Application.DTOs.OrderDto?>(data, true));

            _serviceResponseHelperMock.Setup(x => x.SetError<Application.DTOs.OrderDto?>(It.IsAny<Application.DTOs.OrderDto?>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()))
                .Returns((Application.DTOs.OrderDto? data, string msg, int code, bool log) => new OrderManagement.Common.Models.ServiceResponse<Application.DTOs.OrderDto?>(data, new OrderManagement.Common.Models.ErrorInfo(msg), false));

            _handler = new GetOrderByIdQueryHandler(
                _orderRepositoryMock.Object,
                _mapperMock.Object, 
                _serviceResponseHelperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        /// <summary>
        /// Tests that Handle returns success with the correct OrderDto when an order exists.
        /// </summary>
        public async Task Handle_Should_ReturnSuccess_WhenOrderExists()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new Order { Id = orderId, ProductDetails = "Test", Price = 100 };
            var orderDto = new Application.DTOs.OrderDto { Id = orderId, ProductDetails = "Test", Price = 100 };

            _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId)).ReturnsAsync(order);
            _mapperMock.Setup(x => x.Map<Application.DTOs.OrderDto>(order)).Returns(orderDto);

            var query = new GetOrderByIdQuery(orderId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccessful.Should().BeTrue();
            result.Result.Should().Be(orderDto);
        }

        [Fact]
        /// <summary>
        /// Tests that Handle returns an error response when the requested order does not exist.
        /// </summary>
        public async Task Handle_Should_ReturnError_WhenOrderDoesNotExist()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId)).ReturnsAsync((Order)null);

            var query = new GetOrderByIdQuery(orderId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccessful.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error.Message.Should().Contain("not found");
        }
    }
}
