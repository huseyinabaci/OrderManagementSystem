namespace OrderManagement.WebAPI.Models
{
    /// <summary>
    /// Represents a request model for creating a new order.
    /// </summary>
    public class CreateOrderRequest
    {
        /// <summary>
        /// Gets or sets the product details for the order.
        /// </summary>
        public string ProductDetails { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the price of the order.
        /// </summary>
        public decimal Price { get; set; }
    }
}
