using MediatR;
using OrderManagement.Common.Models;

namespace OrderManagement.Application.Features.Order.Commands.CreateOrder
{
    /// <summary>
    /// CQRS command for creating a new order
    /// </summary>
    public class CreateOrderCommand : IRequest<ServiceResponse<Guid>>
    {
        /// <summary>
        /// Gets or sets the product details
        /// </summary>
        public string ProductDetails { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the price of the order
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Initializes a new instance of the CreateOrderCommand class
        /// </summary>
        /// <param name="productDetails">The product details</param>
        /// <param name="price">The order price</param>
        public CreateOrderCommand(string productDetails, decimal price)
        {
            ProductDetails = productDetails;
            Price = price;
        }
    }
}
