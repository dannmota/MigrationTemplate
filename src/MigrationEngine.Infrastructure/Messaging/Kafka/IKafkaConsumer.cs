namespace MigrationEngine.Infrastructure.Messaging.Kafka;

/// <summary>
/// Abstraction for Kafka consumer operations.
/// Implement this interface with your company's Kafka SDK.
/// </summary>
public interface IKafkaConsumer
{
    /// <summary>
    /// Subscribes to one or more Kafka topics.
    /// </summary>
    /// <param name="topics">The topics to subscribe to.</param>
    void Subscribe(params string[] topics);

    /// <summary>
    /// Consumes a message from the subscribed topics.
    /// </summary>
    /// <typeparam name="TMessage">The expected message type.</typeparam>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The consumed message result.</returns>
    Task<ConsumeResult<TMessage>?> ConsumeAsync<TMessage>(CancellationToken cancellationToken = default)
        where TMessage : class;

    /// <summary>
    /// Commits the offset for the last consumed message.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Closes the consumer connection.
    /// </summary>
    void Close();
}

/// <summary>
/// Represents the result of a Kafka consume operation.
/// </summary>
/// <typeparam name="TMessage">The message type.</typeparam>
public class ConsumeResult<TMessage> where TMessage : class
{
    /// <summary>
    /// The deserialized message.
    /// </summary>
    public TMessage Message { get; init; } = default!;

    /// <summary>
    /// The topic the message was consumed from.
    /// </summary>
    public string Topic { get; init; } = string.Empty;

    /// <summary>
    /// The partition the message was consumed from.
    /// </summary>
    public int Partition { get; init; }

    /// <summary>
    /// The offset of the message.
    /// </summary>
    public long Offset { get; init; }

    /// <summary>
    /// The message key (if any).
    /// </summary>
    public string? Key { get; init; }

    /// <summary>
    /// The message headers.
    /// </summary>
    public IDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// The timestamp of the message.
    /// </summary>
    public DateTime Timestamp { get; init; }
}
