using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.Entities
{
    /// <summary>
    /// Represents an inbox message for tracking received domain events
    /// </summary>
    public class InboxMessage
    {
        /// <summary>
        /// Gets or sets the unique identifier for the inbox message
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
        /// Gets or sets the timestamp when the message was received in UTC
        /// </summary>
        public DateTime ReceivedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the message was successfully processed, if applicable
        /// </summary>
        public DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// Gets or sets any error message encountered during processing
        /// </summary>
        public string? Error { get; set; }
    }
}
