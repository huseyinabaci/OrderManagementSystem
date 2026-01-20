using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Persistence.Data
{
    /// <summary>
    /// Provides Entity Framework Core mapping configuration for the OutboxMessage entity.
    /// </summary>
    public static class OutboxMessageMappings
    {
        /// <summary>
        /// Configures the database mapping and constraints for the OutboxMessage entity.
        /// </summary>
        /// <param name="entity">The entity type builder for OutboxMessage configuration.</param>
        public static void OnModelCreating(EntityTypeBuilder<OutboxMessage> entity)
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Type)
                  .IsRequired();

            entity.Property(e => e.Content)
                  .IsRequired();
        }
    }
}
