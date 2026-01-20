using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Persistence.Data
{
    /// <summary>
    /// Entity Framework configuration mappings for the Order entity
    /// </summary>
    public static class OrderMappings
    {
        /// <summary>
        /// Configures the Order entity mapping including primary key, properties, and constraints
        /// </summary>
        /// <param name="entity">The entity type builder for Order</param>
        public static void OnModelCreating(EntityTypeBuilder<Order> entity)
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ProductDetails)
                  .IsRequired()
                  .HasMaxLength(500);

            entity.Property(e => e.Price)
                  .HasPrecision(18, 2);

            entity.Property(e => e.Status)
                  .IsRequired();

            entity.Property(e => e.CreatedAt)
                  .IsRequired();
        }
    }
}
