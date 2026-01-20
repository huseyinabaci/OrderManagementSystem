using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.Entities
{
    /// <summary>
    /// Represents an outbox message for publishing domain events to external systems
    /// </summary>
    public class OutboxMessage
    {
        /// <summary>
        /// Gets or sets the unique identifier for the outbox message
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the type of the event contained in this message
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the serialized content of the event
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation timestamp of the message in UTC
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the message was successfully published, if applicable
        /// </summary>
        public DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// Gets or sets any error message encountered during processing
        /// </summary>
        public string? Error { get; set; }
    }
}
