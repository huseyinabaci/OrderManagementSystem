using AutoMapper;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OrderManagement.API.Controllers;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Features.Order.Commands.CreateOrder;
using OrderManagement.Application.Features.Order.Queries.GetAllOrders;
using OrderManagement.Application.Features.Order.Queries.GetOrderById;
using OrderManagement.Common.Models;
using OrderManagement.WebAPI.Models;
using Xunit;

namespace OrderManagement.Tests.Controllers
{
    /// <summary>
    /// Unit tests for the OrdersController class.
    /// </summary>
    public class OrdersControllerTests
    {

        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly OrdersController _controller;

        /// <summary>
        /// Initializes a new instance of the OrdersControllerTests class and sets up test dependencies.
        /// </summary>
        public OrdersControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _controller = new OrdersController(_mediatorMock.Object, _mapperMock.Object);
        }

        [Fact]
        /// <summary>
        /// Tests that CreateOrder returns AcceptedResult with success response when order is created successfully.
        /// </summary>
        public async Task CreateOrder_Should_ReturnAccepted_WhenOrderCreatedSuccessfully()
        {
            // Arrange
            var request = new CreateOrderRequest { ProductDetails = "Laptop", Price = 1500 };
            var orderDto = new CreateOrderDto { ProductDetails = "Laptop", Price = 1500 };
            var orderId = Guid.NewGuid();
            var response = new OrderManagement.Common.Models.ServiceResponse<Guid>(orderId, true);

            _mapperMock.Setup(m => m.Map<CreateOrderDto>(request)).Returns(orderDto);
            _mediatorMock.Setup(m => m.Send(It.IsAny<CreateOrderCommand>(), default)).ReturnsAsync(response);

            // Act
            var result = await _controller.CreateOrder(request);

            // Assert
            var acceptedResult = result.Should().BeOfType<AcceptedResult>().Subject;
            var returnResponse = acceptedResult.Value.Should().BeAssignableTo<OrderManagement.Common.Models.ServiceResponse<Guid>>().Subject;
            returnResponse.IsSuccessful.Should().BeTrue();
            returnResponse.Result.Should().Be(orderId);
        }

        [Fact]
        /// <summary>
        /// Tests that CreateOrder returns BadRequestObjectResult when order creation fails.
        /// </summary>
        public async Task CreateOrder_Should_ReturnBadRequest_WhenCreationFails()
        {
            // Arrange
            var request = new CreateOrderRequest { ProductDetails = "Laptop", Price = 1500 };
            var orderDto = new CreateOrderDto { ProductDetails = "Laptop", Price = 1500 };
            var response = new OrderManagement.Common.Models.ServiceResponse<Guid>(Guid.Empty, new ErrorInfo("Error"), false);

            _mapperMock.Setup(m => m.Map<CreateOrderDto>(request)).Returns(orderDto);
            _mediatorMock.Setup(m => m.Send(It.IsAny<CreateOrderCommand>(), default)).ReturnsAsync(response);

            // Act
            var result = await _controller.CreateOrder(request);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        /// <summary>
        /// Tests that GetOrder returns OkObjectResult with the correct OrderDto when the order exists.
        /// </summary>
        public async Task GetOrder_Should_ReturnOk_WhenOrderExists()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var orderDto = new OrderDto { Id = orderId, ProductDetails = "Laptop", Price = 1500 };
            var response = new OrderManagement.Common.Models.ServiceResponse<OrderDto?>(orderDto, true);

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderByIdQuery>(), default)).ReturnsAsync(response);

            // Act
            var result = await _controller.GetOrder(orderId);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnResponse = okResult.Value.Should().BeAssignableTo<OrderManagement.Common.Models.ServiceResponse<OrderDto?>>().Subject;
            returnResponse.IsSuccessful.Should().BeTrue();
            returnResponse.Result.Id.Should().Be(orderId);
        }

        [Fact]
        /// <summary>
        /// Tests that GetOrder returns NotFoundObjectResult when the requested order does not exist.
        /// </summary>
        public async Task GetOrder_Should_ReturnNotFound_WhenOrderDoesNotExist()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var response = new OrderManagement.Common.Models.ServiceResponse<OrderDto?>(null, new ErrorInfo("Not Found"), false);

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderByIdQuery>(), default)).ReturnsAsync(response);

            // Act
            var result = await _controller.GetOrder(orderId);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        /// <summary>
        /// Tests that GetAllOrders returns OkObjectResult with a list of orders.
        /// </summary>
        public async Task GetAllOrders_Should_ReturnOk_WithList()
        {
            // Arrange
            var orders = new List<OrderDto>
            {
                new OrderDto { ProductDetails = "Product 1", Price = 100 },
                new OrderDto { ProductDetails = "Product 2", Price = 200 }
            };
            var response = new OrderManagement.Common.Models.ServiceResponse<IEnumerable<OrderDto>>(orders, true);

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllOrdersQuery>(), default)).ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllOrders();

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnResponse = okResult.Value.Should().BeAssignableTo<OrderManagement.Common.Models.ServiceResponse<IEnumerable<OrderDto>>>().Subject;
            returnResponse.Result.Should().HaveCount(2);
        }
    }
}
