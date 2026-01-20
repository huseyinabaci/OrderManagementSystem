using Microsoft.Extensions.Options;
using OrderManagement.Application.Abstractions.Messaging;
using RabbitMQ.Client;

namespace OrderManagement.Infrastructure.Messaging
{
    /// <summary>
    /// Factory for creating RabbitMQ connections and channels with centralized configuration
    /// </summary>
    public class RabbitMqConnectionFactory : IRabbitMqConnectionFactory
    {
        private readonly RabbitMqSettings _settings;

        /// <summary>
        /// Initializes a new instance of the RabbitMqConnectionFactory class
        /// </summary>
        /// <param name="settings">RabbitMQ configuration settings</param>
        public RabbitMqConnectionFactory(IOptions<RabbitMqSettings> settings)
        {
            _settings = settings.Value;
        }

        /// <summary>
        /// Creates a new RabbitMQ connection using configured settings
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A new RabbitMQ connection</returns>
        public async Task<IConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            return await factory.CreateConnectionAsync(cancellationToken);
        }

        /// <summary>
        /// Creates a new channel from an existing connection
        /// </summary>
        /// <param name="connection">The connection to create the channel from</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A new RabbitMQ channel</returns>
        public async Task<IChannel> CreateChannelAsync(IConnection connection, CancellationToken cancellationToken = default)
        {
            return await connection.CreateChannelAsync(cancellationToken: cancellationToken);
        }
    }
}
