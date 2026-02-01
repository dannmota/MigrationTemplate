using System.Text.Json;

namespace MigrationEngine.Worker.Consumers;

/// <summary>
/// Base class for message consumers that handles JSON deserialization.
/// </summary>
/// <typeparam name="TMessage">The message type.</typeparam>
public abstract class BaseMessageConsumer<TMessage> : IMessageConsumer<TMessage>
    where TMessage : class
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <inheritdoc />
    public abstract string MessageName { get; }

    /// <inheritdoc />
    public async Task HandleAsync(string messageJson, CancellationToken cancellationToken)
    {
        var message = JsonSerializer.Deserialize<TMessage>(messageJson, JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize message to {typeof(TMessage).Name}");

        await HandleAsync(message, cancellationToken);
    }

    /// <inheritdoc />
    public abstract Task HandleAsync(TMessage message, CancellationToken cancellationToken);
}
