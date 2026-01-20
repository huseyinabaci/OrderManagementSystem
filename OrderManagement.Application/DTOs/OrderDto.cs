using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.DTOs
{
    /// <summary>
    /// Data transfer object representing an order for API responses
    /// </summary>
    public class OrderDto
    {
        /// <summary>
        /// Gets or sets the order identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the product details
        /// </summary>
        public string ProductDetails { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the order price
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the order status
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation timestamp in UTC
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
