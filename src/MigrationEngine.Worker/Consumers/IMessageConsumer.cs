namespace MigrationEngine.Worker.Consumers;

/// <summary>
/// Interface for message consumers that handle messages based on their "name" property.
/// </summary>
public interface IMessageConsumer
{
    /// <summary>
    /// The message name this consumer handles (e.g., "CONFIGURE_MIGRATION_COMMAND").
    /// </summary>
    string MessageName { get; }

    /// <summary>
    /// Handles the raw JSON message.
    /// </summary>
    /// <param name="messageJson">The raw JSON message.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task HandleAsync(string messageJson, CancellationToken cancellationToken);
}

/// <summary>
/// Generic interface for strongly-typed message consumers.
/// </summary>
/// <typeparam name="TMessage">The message type.</typeparam>
public interface IMessageConsumer<TMessage> : IMessageConsumer
    where TMessage : class
{
    /// <summary>
    /// Handles the deserialized message.
    /// </summary>
    /// <param name="message">The deserialized message.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task HandleAsync(TMessage message, CancellationToken cancellationToken);
}
