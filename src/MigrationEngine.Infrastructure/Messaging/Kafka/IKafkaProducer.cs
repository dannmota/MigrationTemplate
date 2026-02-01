namespace MigrationEngine.Infrastructure.Messaging.Kafka;

/// <summary>
/// Abstraction for Kafka producer operations.
/// Implement this interface with your company's Kafka SDK.
/// </summary>
public interface IKafkaProducer
{
    /// <summary>
    /// Produces a message to a Kafka topic.
    /// </summary>
    /// <typeparam name="TMessage">The message type.</typeparam>
    /// <param name="topic">The target topic.</param>
    /// <param name="message">The message to produce.</param>
    /// <param name="key">Optional partition key.</param>
    /// <param name="headers">Optional message headers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ProduceAsync<TMessage>(
        string topic,
        TMessage message,
        string? key = null,
        IDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default) where TMessage : class;

    /// <summary>
    /// Produces a raw byte message to a Kafka topic.
    /// </summary>
    /// <param name="topic">The target topic.</param>
    /// <param name="value">The message bytes.</param>
    /// <param name="key">Optional partition key.</param>
    /// <param name="headers">Optional message headers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ProduceAsync(
        string topic,
        byte[] value,
        string? key = null,
        IDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default);
}
