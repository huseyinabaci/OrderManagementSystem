using OrderManagement.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.Entities
{
    /// <summary>
    /// Represents an order entity in the domain model
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Gets or sets the unique identifier for the order
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the product details for the order
        /// </summary>
        public string ProductDetails { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the price of the order
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the current status of the order
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp of the order in UTC
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
