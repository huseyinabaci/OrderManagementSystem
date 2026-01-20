using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;
using System.Text;
using OrderManagement.Infrastructure.Messaging;
using OrderManagement.Persistence.Contexts.Main;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Events;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Common.Enums;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Common.Settings;


namespace OrderManagement.Worker.Services
{
    /// <summary>
    /// Background service for processing order messages from RabbitMQ message queue
    /// </summary>
    public class OrderProcessingWorker : BackgroundService
    {
        private readonly ILogger<OrderProcessingWorker> _logger;
        private readonly RabbitMqSettings _settings;
        private readonly WorkerSettings _workerSettings;
        private readonly IServiceProvider _serviceProvider;
        private readonly IRabbitMqConnectionFactory _connectionFactory;
        private IConnection? _connection;
        private IChannel? _channel;

        /// <summary>
        /// Initializes a new instance of the OrderProcessingWorker class
        /// </summary>
        /// <param name="logger">Logger instance for diagnostic messages</param>
        /// <param name="settings">RabbitMQ configuration settings</param>
        /// <param name="connectionFactory">Factory for creating RabbitMQ connections</param>
        /// <param name="serviceProvider">Service provider for dependency injection</param>
        public OrderProcessingWorker(
            ILogger<OrderProcessingWorker> logger,
            IOptions<RabbitMqSettings> settings,
            IOptions<WorkerSettings> workerSettings,
            IRabbitMqConnectionFactory connectionFactory,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _settings = settings.Value;
            _workerSettings = workerSettings.Value;
            _connectionFactory = connectionFactory;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Executes the background service, continuously listening for order messages from RabbitMQ
        /// </summary>
        /// <param name="stoppingToken">Cancellation token to stop the service</param>
        /// <returns>A task representing the asynchronous operation</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                await InitRabbitMQ(stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(_channel!);
                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    try
                    {
                        await ProcessOrderAsync(message, stoppingToken);
                        await _channel!.BasicAckAsync(ea.DeliveryTag, false);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message");

                        await _channel!.BasicNackAsync(ea.DeliveryTag, false, false);
                    }
                };

                await _channel!.BasicConsumeAsync(queue: _settings.QueueName, autoAck: false, consumer: consumer);

                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("OrderProcessingWorker is shutting down gracefully.");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "OrderProcessingWorker failed to start or execution stopped unexpectedly.");
            }
        }

        /// <summary>
        /// Initializes the RabbitMQ connection and channel
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A task representing the asynchronous operation</returns>
        private async Task InitRabbitMQ(CancellationToken cancellationToken)
        {
            _connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            _channel = await _connectionFactory.CreateChannelAsync(_connection, cancellationToken);

            await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);
        }

        /// <summary>
        /// Processes an order message by updating order status and recording in inbox
        /// </summary>
        /// <param name="message">The serialized order event message</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A task representing the asynchronous operation</returns>
        private async Task ProcessOrderAsync(string message, CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(message);
            if (orderEvent == null)
            {
                _logger.LogWarning("Could not deserialize message to OrderCreatedEvent");
                return;
            }

            var alreadyProcessed = await dbContext.InboxMessages.AnyAsync(m => m.Id == orderEvent.OrderId, cancellationToken);
            if (alreadyProcessed)
            {
                _logger.LogInformation("Message for Order {OrderId} already processed. Skipping.", orderEvent.OrderId);
                return;
            }

            var order = await dbContext.Orders.FindAsync(new object[] { orderEvent.OrderId }, cancellationToken);
            if (order != null)
            {
                order.Status = OrderStatus.Completed;

                var inboxMessage = new OrderManagement.Domain.Entities.InboxMessage
                {
                    Id = orderEvent.OrderId,
                    Type = OrderManagement.Common.Constants.EventTypes.OrderCreated,
                    Content = message,
                    ReceivedAt = DateTime.UtcNow,
                    ProcessedAt = DateTime.UtcNow
                };

                await dbContext.InboxMessages.AddAsync(inboxMessage, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Order {OrderId} processed and status updated to Completed.", order.Id);
            }
            else
            {
                _logger.LogWarning("Order {OrderId} not found in database.", orderEvent.OrderId);
            }
        }

        /// <summary>
        /// Stops the background service and disposes of RabbitMQ resources
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A task representing the asynchronous operation</returns>
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            try
            {
                if (_channel != null)
                {
                    await _channel.CloseAsync();
                }

                if (_connection != null)
                {
                    await _connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while closing RabbitMQ connection and channel");
            }

            await base.StopAsync(cancellationToken);
        }
    }
}