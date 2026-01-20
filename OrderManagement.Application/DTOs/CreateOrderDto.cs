using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.DTOs
{
    /// <summary>
    /// Data transfer object for creating a new order
    /// </summary>
    public class CreateOrderDto
    {
        /// <summary>
        /// Gets or sets the product details for the order
        /// </summary>
        public string ProductDetails { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the price of the order
        /// </summary>
        public decimal Price { get; set; }
    }
}
