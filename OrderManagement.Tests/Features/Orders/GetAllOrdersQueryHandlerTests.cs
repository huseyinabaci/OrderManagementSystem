using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OrderManagement.Application.Features.Order.Queries.GetAllOrders;
using OrderManagement.Common.Helpers;
using OrderManagement.Domain.Abstractions.Repositories;
using OrderManagement.Domain.Entities;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrderManagement.Tests.Features.Orders
{
    /// <summary>
    /// Unit tests for the GetAllOrdersQueryHandler class.
    /// </summary>
    public class GetAllOrdersQueryHandlerTests
    {
        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<AutoMapper.IMapper> _mapperMock;
        private readonly Mock<IServiceResponseHelper> _serviceResponseHelperMock;
        private readonly Mock<ILogger<GetAllOrdersQuery>> _loggerMock;
        private readonly GetAllOrdersQueryHandler _handler;

        public GetAllOrdersQueryHandlerTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _mapperMock = new Mock<AutoMapper.IMapper>();
            _serviceResponseHelperMock = new Mock<IServiceResponseHelper>();
            _loggerMock = new Mock<ILogger<GetAllOrdersQuery>>();

            _serviceResponseHelperMock.Setup(x => x.SetSuccess(It.IsAny<IEnumerable<Application.DTOs.OrderDto>>()))
                .Returns((IEnumerable<Application.DTOs.OrderDto> data) => new OrderManagement.Common.Models.ServiceResponse<IEnumerable<Application.DTOs.OrderDto>>(data, true));

            _handler = new GetAllOrdersQueryHandler(
                _orderRepositoryMock.Object,
                _mapperMock.Object,
                _serviceResponseHelperMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        /// <summary>
        /// Tests that Handle returns all orders with correct mappings and successful response.
        /// </summary>
        public async Task Handle_Should_ReturnAllOrders()
        {
            // Arrange
            var orders = new List<Order>
            {
                new Order { Id = Guid.NewGuid(), ProductDetails = "Order 1", Price = 100 },
                new Order { Id = Guid.NewGuid(), ProductDetails = "Order 2", Price = 200 }
            };

            var orderDtos = new List<Application.DTOs.OrderDto>
            {
                new Application.DTOs.OrderDto { ProductDetails = "Order 1", Price = 100 },
                new Application.DTOs.OrderDto { ProductDetails = "Order 2", Price = 200 }
            };

            _orderRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(orders);
            _mapperMock.Setup(x => x.Map<IEnumerable<Application.DTOs.OrderDto>>(orders)).Returns(orderDtos);

            var query = new GetAllOrdersQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccessful.Should().BeTrue();
            result.Result.Should().HaveCount(2);
            result.Result.Should().BeEquivalentTo(orderDtos);
        }
    }
}
