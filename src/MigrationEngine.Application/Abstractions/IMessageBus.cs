using MigrationEngine.Contracts.Messaging;

namespace MigrationEngine.Application.Abstractions;

/// <summary>
/// Abstraction for publishing messages to external message brokers (e.g., Kafka).
/// </summary>
public interface IMessageBus
{
    /// <summary>
    /// Publishes a command to the message bus.
    /// </summary>
    /// <typeparam name="TCommand">The type of the command.</typeparam>
    /// <param name="command">The command to publish.</param>
    /// <param name="topic">Optional topic override. If not specified, uses default topic for the command type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task PublishCommandAsync<TCommand>(TCommand command, string? topic = null, CancellationToken cancellationToken = default)
        where TCommand : class, ICommand;

    /// <summary>
    /// Publishes an event to the message bus.
    /// </summary>
    /// <typeparam name="TEvent">The type of the event.</typeparam>
    /// <param name="event">The event to publish.</param>
    /// <param name="topic">Optional topic override. If not specified, uses default topic for the event type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task PublishEventAsync<TEvent>(TEvent @event, string? topic = null, CancellationToken cancellationToken = default)
        where TEvent : class, IEvent;

    /// <summary>
    /// Publishes a message with a specific key for partitioning.
    /// </summary>
    /// <typeparam name="TMessage">The type of the message.</typeparam>
    /// <param name="message">The message to publish.</param>
    /// <param name="key">The partition key.</param>
    /// <param name="topic">Optional topic override.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task PublishAsync<TMessage>(TMessage message, string key, string? topic = null, CancellationToken cancellationToken = default)
        where TMessage : class, IMessage;
}
