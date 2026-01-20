using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Abstractions.Repositories;
using OrderManagement.Domain.Entities;
using OrderManagement.Persistence.Contexts.Main;

namespace OrderManagement.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Order entity operations with support for outbox and inbox messaging patterns.
    /// </summary>
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the OrderRepository class.
        /// </summary>
        /// <param name="context">The application database context.</param>
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves an order by its unique identifier.
        /// </summary>
        /// <param name="id">The order identifier.</param>
        /// <returns>The order if found; otherwise, null.</returns>
        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _context.Orders.FindAsync(id);
        }

        /// <summary>
        /// Retrieves all orders sorted by creation date in descending order.
        /// </summary>
        /// <returns>A collection of all orders.</returns>
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders.OrderByDescending(o => o.CreatedAt).ToListAsync();
        }

        /// <summary>
        /// Adds a new order to the repository.
        /// </summary>
        /// <param name="order">The order to add.</param>
        /// <returns>The added order.</returns>
        public async Task<Order> AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            return order;
        }

        /// <summary>
        /// Updates an existing order.
        /// </summary>
        /// <param name="order">The order to update.</param>
        public Task UpdateAsync(Order order)
        {
            _context.Orders.Update(order);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Adds an outbox message for eventual consistency and event publishing.
        /// </summary>
        /// <param name="message">The outbox message to add.</param>
        public async Task AddOutboxMessageAsync(OutboxMessage message)
        {
            await _context.OutboxMessages.AddAsync(message);
        }

        /// <summary>
        /// Checks if an inbox message for a specific order has been processed.
        /// </summary>
        /// <param name="orderId">The order identifier to check.</param>
        /// <returns>True if the message has been processed; otherwise, false.</returns>
        public async Task<bool> IsInboxMessageProcessedAsync(Guid orderId)
        {
            return await _context.InboxMessages.AnyAsync(m => m.Content == $"Processed Order {orderId}");
        }

        /// <summary>
        /// Adds an inbox message for idempotency and duplicate detection.
        /// </summary>
        /// <param name="message">The inbox message to add.</param>
        /// <param name="orderId">The order identifier associated with the message.</param>
        public async Task AddInboxMessageAsync(InboxMessage message, Guid orderId)
        {
            await _context.InboxMessages.AddAsync(message);
        }

        /// <summary>
        /// Saves all pending changes to the database.
        /// </summary>
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}