using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Events;
using OrderManagement.Common.Settings;
using OrderManagement.Persistence.Contexts.Main;
using System.Text.Json;

namespace OrderManagement.Infrastructure.Services
{
    /// <summary>
    /// Background service for publishing outbox messages to RabbitMQ
    /// </summary>
    public class OutboxPublisherBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OutboxPublisherBackgroundService> _logger;
        private readonly WorkerSettings _workerSettings;

        /// <summary>
        /// Initializes a new instance of the OutboxPublisherBackgroundService class
        /// </summary>
        /// <param name="serviceProvider">Service provider for dependency injection</param>
        /// <param name="logger">Logger instance for diagnostic messages</param>
        /// <param name="workerSettings">Worker configuration settings</param>
        public OutboxPublisherBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<OutboxPublisherBackgroundService> logger,
            IOptions<WorkerSettings> workerSettings)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _workerSettings = workerSettings.Value;
        }

        /// <summary>
        /// Executes the background service, continuously polling and publishing outbox messages
        /// </summary>
        /// <param name="stoppingToken">Cancellation token to stop the service</param>
        /// <returns>A task representing the asynchronous operation</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessOutboxMessagesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing outbox messages");
                }

                await Task.Delay(_workerSettings.OutboxPollingIntervalMs, stoppingToken);
            }
        }

        /// <summary>
        /// Processes pending outbox messages and publishes them to RabbitMQ
        /// </summary>
        /// <param name="stoppingToken">Cancellation token</param>
        /// <returns>A task representing the asynchronous operation</returns>
        private async Task ProcessOutboxMessagesAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var messageProducer = scope.ServiceProvider.GetRequiredService<IMessageProducer>();

            var messages = await dbContext.OutboxMessages
                .Where(m => m.ProcessedAt == null)
                .Take(10)
                .ToListAsync(stoppingToken);

            if (!messages.Any()) return;

            foreach (var message in messages)
            {
                try
                {
                    if (message.Type == OrderManagement.Common.Constants.EventTypes.OrderCreated)
                    {
                        var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(message.Content);
                        if (orderEvent != null)
                        {
                            await messageProducer.PublishOrderCreatedEventAsync(orderEvent);
                            _logger.LogInformation("Published OrderCreatedEvent for Message {MessageId}", message.Id);
                        }
                    }

                    message.ProcessedAt = DateTime.UtcNow;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to publish message {MessageId}", message.Id);
                    message.Error = ex.Message;
                }
            }

            await dbContext.SaveChangesAsync(stoppingToken);
        }
    }
}
