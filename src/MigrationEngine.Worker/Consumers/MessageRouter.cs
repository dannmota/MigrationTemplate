using System.Text.Json;
using MigrationEngine.Contracts.Messaging;

namespace MigrationEngine.Worker.Consumers;

/// <summary>
/// Routes incoming messages to the appropriate consumer based on the "name" property.
/// </summary>
public interface IMessageRouter
{
    /// <summary>
    /// Routes a message to the appropriate consumer.
    /// </summary>
    /// <param name="messageJson">The raw JSON message.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a consumer was found and handled the message, false otherwise.</returns>
    Task<bool> RouteAsync(string messageJson, CancellationToken cancellationToken);
}

/// <summary>
/// Default implementation of IMessageRouter.
/// </summary>
public class MessageRouter : IMessageRouter
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MessageRouter> _logger;
    private readonly Dictionary<string, Type> _consumerTypes;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public MessageRouter(
        IServiceProvider serviceProvider,
        IEnumerable<IMessageConsumer> consumers,
        ILogger<MessageRouter> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;

        // Build a map of message names to consumer types
        _consumerTypes = consumers.ToDictionary(
            c => c.MessageName,
            c => c.GetType(),
            StringComparer.OrdinalIgnoreCase);

        _logger.LogInformation(
            "MessageRouter initialized with {Count} consumers: {Consumers}",
            _consumerTypes.Count,
            string.Join(", ", _consumerTypes.Keys));
    }

    public async Task<bool> RouteAsync(string messageJson, CancellationToken cancellationToken)
    {
        // First, extract the message name from the envelope
        var envelope = JsonSerializer.Deserialize<MessageEnvelope>(messageJson, JsonOptions);

        if (envelope == null || string.IsNullOrEmpty(envelope.Name))
        {
            _logger.LogWarning("Received message without 'name' property. Message will be skipped.");
            return false;
        }

        _logger.LogDebug(
            "Routing message with name: {MessageName}, CorrelationId: {CorrelationId}",
            envelope.Name,
            envelope.CorrelationId);

        // Find the consumer for this message type
        if (!_consumerTypes.TryGetValue(envelope.Name, out var consumerType))
        {
            _logger.LogWarning(
                "No consumer registered for message name: {MessageName}. Message will be skipped.",
                envelope.Name);
            return false;
        }

        // Resolve the consumer from the scoped service provider
        var consumer = _serviceProvider.GetService(consumerType) as IMessageConsumer;

        if (consumer == null)
        {
            _logger.LogError(
                "Failed to resolve consumer of type {ConsumerType} for message: {MessageName}",
                consumerType.Name,
                envelope.Name);
            return false;
        }

        // Handle the message
        await consumer.HandleAsync(messageJson, cancellationToken);

        _logger.LogDebug(
            "Message {MessageName} handled successfully by {ConsumerType}",
            envelope.Name,
            consumerType.Name);

        return true;
    }
}
