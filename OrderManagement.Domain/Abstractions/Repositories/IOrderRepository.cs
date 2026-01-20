using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.Abstractions.Repositories
{
    /// <summary>
    /// Repository interface for managing orders and related messaging operations
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Retrieves an order by its unique identifier
        /// </summary>
        /// <param name="id">The order identifier</param>
        /// <returns>The order if found; otherwise null</returns>
        Task<Order?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all orders
        /// </summary>
        /// <returns>A collection of all orders</returns>
        Task<IEnumerable<Order>> GetAllAsync();

        /// <summary>
        /// Adds a new order to the repository
        /// </summary>
        /// <param name="order">The order to add</param>
        /// <returns>The added order</returns>
        Task<Order> AddAsync(Order order);

        /// <summary>
        /// Updates an existing order
        /// </summary>
        /// <param name="order">The order to update</param>
        /// <returns>A task representing the asynchronous operation</returns>
        Task UpdateAsync(Order order);

        /// <summary>
        /// Adds an outbox message for event publishing
        /// </summary>
        /// <param name="message">The outbox message to add</param>
        /// <returns>A task representing the asynchronous operation</returns>
        Task AddOutboxMessageAsync(OutboxMessage message);

        /// <summary>
        /// Saves all changes to the data store
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        Task SaveChangesAsync();

        /// <summary>
        /// Checks if an inbox message has been processed
        /// </summary>
        /// <param name="orderId">The order identifier</param>
        /// <returns>True if the message has been processed; otherwise false</returns>
        Task<bool> IsInboxMessageProcessedAsync(Guid orderId);

        /// <summary>
        /// Adds an inbox message for tracking received events
        /// </summary>
        /// <param name="message">The inbox message to add</param>
        /// <param name="orderId">The order identifier associated with the message</param>
        /// <returns>A task representing the asynchronous operation</returns>
        Task AddInboxMessageAsync(InboxMessage message, Guid orderId);
    }
}
