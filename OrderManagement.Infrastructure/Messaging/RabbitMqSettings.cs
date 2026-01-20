using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Infrastructure.Messaging
{
    /// <summary>
    /// Configuration settings for RabbitMQ connection and messaging
    /// </summary>
    public class RabbitMqSettings
    {
        /// <summary>
        /// Configuration section name for RabbitMQ settings in appsettings.json
        /// </summary>
        public const string SectionName = "RabbitMQ";

        /// <summary>
        /// Gets or sets the RabbitMQ server hostname or IP address
        /// </summary>
        public string HostName { get; set; } = "localhost";

        /// <summary>
        /// Gets or sets the RabbitMQ server port number
        /// </summary>
        public int Port { get; set; } = 5672;

        /// <summary>
        /// Gets or sets the RabbitMQ server username for authentication
        /// </summary>
        public string UserName { get; set; } = "guest";

        /// <summary>
        /// Gets or sets the RabbitMQ server password for authentication
        /// </summary>
        public string Password { get; set; } = "guest";

        /// <summary>
        /// Gets or sets the name of the main queue for order messages
        /// </summary>
        public string QueueName { get; set; } = "orders_queue";

        /// <summary>
        /// Dead Letter Queue name for failed messages
        /// </summary>
        public string DeadLetterQueueName { get; set; } = "orders_dead_letter_queue";

        /// <summary>
        /// Maximum number of retry attempts before sending to DLQ
        /// </summary>
        public int MaxRetryCount { get; set; } = 3;
    }
}
