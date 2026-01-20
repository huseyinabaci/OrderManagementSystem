using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Persistence.Data;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace OrderManagement.Persistence.Contexts.Main
{
    /// <summary>
    /// Entity Framework DbContext for the Order Management database
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the ApplicationDbContext class
        /// </summary>
        /// <param name="options">The database context options</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the Orders table
        /// </summary>
        public DbSet<Order> Orders { get; set; } = null!;

        /// <summary>
        /// Gets or sets the OutboxMessages table for event publishing
        /// </summary>
        public DbSet<OutboxMessage> OutboxMessages { get; set; } = null!;

        /// <summary>
        /// Gets or sets the InboxMessages table for event tracking
        /// </summary>
        public DbSet<InboxMessage> InboxMessages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            _ = modelBuilder.Entity<Order>(OrderMappings.OnModelCreating);
            _ = modelBuilder.Entity<OutboxMessage>(OutboxMessageMappings.OnModelCreating);
            _ = modelBuilder.Entity<InboxMessage>(InboxMessageMappings.OnModelCreating);
        }
    }
}
