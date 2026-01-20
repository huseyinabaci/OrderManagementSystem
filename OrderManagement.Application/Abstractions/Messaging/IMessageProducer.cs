using OrderManagement.Application.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Abstractions.Messaging
{
    /// <summary>
    /// Interface for publishing application events to external messaging systems
    /// </summary>
    public interface IMessageProducer
    {
        /// <summary>
        /// Publishes an OrderCreatedEvent to the message queue asynchronously
        /// </summary>
        /// <param name="orderEvent">The order created event to publish</param>
        /// <returns>A task representing the asynchronous operation</returns>
        Task PublishOrderCreatedEventAsync(OrderCreatedEvent orderEvent);
    }
}
