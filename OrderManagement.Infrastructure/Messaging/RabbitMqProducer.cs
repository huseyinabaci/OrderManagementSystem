using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text.Json;
using System.Text;

namespace OrderManagement.Infrastructure.Messaging
{
    /// <summary>
    /// RabbitMQ message producer for publishing order events to message queue
    /// </summary>
    public class RabbitMqProducer : IMessageProducer, IDisposable
    {
        private readonly RabbitMqSettings _settings;
        private readonly IRabbitMqConnectionFactory _connectionFactory;
        private readonly ILogger<RabbitMqProducer> _logger;
        private IConnection? _connection;
        private IChannel? _channel;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the RabbitMqProducer class
        /// </summary>
        /// <param name="settings">RabbitMQ configuration settings</param>
        /// <param name="connectionFactory">Factory for creating RabbitMQ connections</param>
        /// <param name="logger">Logger instance for diagnostic messages</param>
        public RabbitMqProducer(
            IOptions<RabbitMqSettings> settings,
            IRabbitMqConnectionFactory connectionFactory,
            ILogger<RabbitMqProducer> logger)
        {
            _settings = settings.Value;
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        /// <summary>
        /// Publishes an OrderCreatedEvent to the message queue asynchronously
        /// </summary>
        /// <param name="orderEvent">The order created event to publish</param>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <exception cref="Exception">Thrown when publishing to the queue fails</exception>
        public async Task PublishOrderCreatedEventAsync(OrderCreatedEvent orderEvent)
        {
            try
            {
                await EnsureConnectionAsync();

                var message = JsonSerializer.Serialize(orderEvent);
                var body = Encoding.UTF8.GetBytes(message);

                var properties = new BasicProperties
                {
                    Persistent = true,
                    ContentType = "application/json"
                };

                await _channel!.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: _settings.QueueName,
                    mandatory: false,
                    basicProperties: properties,
                    body: body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing OrderCreatedEvent for Order {OrderId}", orderEvent.OrderId);
                throw;
            }
        }

        /// <summary>
        /// Ensures a valid connection and channel to RabbitMQ, creating them if necessary
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        private async Task EnsureConnectionAsync()
        {
            if (_connection?.IsOpen == true && _channel?.IsOpen == true)
                return;

            _connection = await _connectionFactory.CreateConnectionAsync();
            _channel = await _connectionFactory.CreateChannelAsync(_connection);
        }

        /// <summary>
        /// Releases the unmanaged resources used by the RabbitMqProducer and optionally releases the managed resources
        /// </summary>
        public void Dispose()
        {
            if (_disposed) return;

            _channel?.Dispose();
            _connection?.Dispose();
            _disposed = true;
        }
    }
}
