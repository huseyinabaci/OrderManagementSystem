using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderManagement.Application.Abstractions.Messaging;
using RabbitMQ.Client;

namespace OrderManagement.Infrastructure.Messaging
{
    /// <summary>
    /// Hosted service that initializes RabbitMQ queues once at application startup
    /// </summary>
    public class RabbitMqInitializer : IHostedService
    {
        private readonly RabbitMqSettings _settings;
        private readonly IRabbitMqConnectionFactory _connectionFactory;
        private readonly ILogger<RabbitMqInitializer> _logger;

        /// <summary>
        /// Initializes a new instance of the RabbitMqInitializer class
        /// </summary>
        /// <param name="settings">RabbitMQ configuration settings</param>
        /// <param name="connectionFactory">Factory for creating RabbitMQ connections</param>
        /// <param name="logger">Logger instance for diagnostic messages</param>
        public RabbitMqInitializer(
            IOptions<RabbitMqSettings> settings,
            IRabbitMqConnectionFactory connectionFactory,
            ILogger<RabbitMqInitializer> logger)
        {
            _settings = settings.Value;
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        /// <summary>
        /// Creates RabbitMQ queues at application startup
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A task representing the asynchronous operation</returns>
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Initializing RabbitMQ queues...");

                using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
                using var channel = await _connectionFactory.CreateChannelAsync(connection, cancellationToken);

                // Declare Dead Letter Queue first
                await channel.QueueDeclareAsync(
                    queue: _settings.DeadLetterQueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: cancellationToken);

                _logger.LogInformation("Dead Letter Queue '{QueueName}' declared.", _settings.DeadLetterQueueName);

                // Declare main queue with DLQ binding
                var queueArguments = new Dictionary<string, object?>
                {
                    { "x-dead-letter-exchange", "" },
                    { "x-dead-letter-routing-key", _settings.DeadLetterQueueName }
                };

                await channel.QueueDeclareAsync(
                    queue: _settings.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: queueArguments,
                    cancellationToken: cancellationToken);

                _logger.LogInformation("Main Queue '{QueueName}' declared with DLQ binding.", _settings.QueueName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize RabbitMQ queues. The application will continue, but messaging may not work correctly.");
            }
        }

        /// <summary>
        /// No-op for stopping the service
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A completed task</returns>
        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
