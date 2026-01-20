using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Persistence.Data
{
    /// <summary>
    /// Entity Framework configuration mappings for the InboxMessage entity
    /// </summary>
    public static class InboxMessageMappings
    {
        /// <summary>
        /// Configures the InboxMessage entity mapping including primary key and properties
        /// </summary>
        /// <param name="entity">The entity type builder for InboxMessage</param>
        public static void OnModelCreating(EntityTypeBuilder<InboxMessage> entity)
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Type)
                  .IsRequired();

            entity.Property(e => e.Content)
                  .IsRequired();
        }
    }
}
