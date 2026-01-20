using RabbitMQ.Client;

namespace OrderManagement.Application.Abstractions.Messaging
{
    /// <summary>
    /// Factory interface for creating RabbitMQ connections and channels
    /// </summary>
    public interface IRabbitMqConnectionFactory
    {
        /// <summary>
        /// Creates a new RabbitMQ connection
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A new RabbitMQ connection</returns>
        Task<IConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new channel from an existing connection
        /// </summary>
        /// <param name="connection">The connection to create the channel from</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A new RabbitMQ channel</returns>
        Task<IChannel> CreateChannelAsync(IConnection connection, CancellationToken cancellationToken = default);
    }
}
