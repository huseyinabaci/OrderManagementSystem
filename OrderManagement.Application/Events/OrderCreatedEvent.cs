using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Events
{
    /// <summary>
    /// Domain event published when a new order is created
    /// </summary>
    public class OrderCreatedEvent
    {
        /// <summary>
        /// Gets or sets the order identifier
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Gets or sets the product details
        /// </summary>
        public string ProductDetails { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the order price
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp in UTC
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
