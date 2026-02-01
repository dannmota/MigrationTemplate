using Microsoft.Extensions.Logging;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Contracts.Messaging;
using MigrationEngine.Domain.Common;
using MigrationEngine.Infrastructure.Messaging.Kafka;

namespace MigrationEngine.Infrastructure.Messaging;

/// <summary>
/// Implementation of IMessageBus using Kafka.
/// </summary>
public class MessageBus : IMessageBus
{
    private readonly IKafkaProducer _producer;
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MessageBus> _logger;

    public MessageBus(
        IKafkaProducer producer,
        ICorrelationIdProvider correlationIdProvider,
        ILogger<MessageBus> logger)
    {
        _producer = producer;
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    public async Task PublishCommandAsync<TCommand>(
        TCommand command,
        string? topic = null,
        CancellationToken cancellationToken = default) where TCommand : class, ICommand
    {
        var targetTopic = topic ?? GetDefaultTopic<TCommand>();
        var headers = CreateHeaders(command.CorrelationId);

        _logger.LogInformation(
            "Publishing command {CommandType} to topic {Topic} with CorrelationId {CorrelationId}",
            typeof(TCommand).Name, targetTopic, command.CorrelationId);

        await _producer.ProduceAsync(targetTopic, command, headers: headers, cancellationToken: cancellationToken);
    }

    public async Task PublishEventAsync<TEvent>(
        TEvent @event,
        string? topic = null,
        CancellationToken cancellationToken = default) where TEvent : class, IEvent
    {
        var targetTopic = topic ?? GetDefaultTopic<TEvent>();
        var headers = CreateHeaders(@event.CorrelationId);

        _logger.LogInformation(
            "Publishing event {EventType} to topic {Topic} with CorrelationId {CorrelationId}",
            typeof(TEvent).Name, targetTopic, @event.CorrelationId);

        await _producer.ProduceAsync(targetTopic, @event, headers: headers, cancellationToken: cancellationToken);
    }

    public async Task PublishAsync<TMessage>(
        TMessage message,
        string key,
        string? topic = null,
        CancellationToken cancellationToken = default) where TMessage : class, IMessage
    {
        var targetTopic = topic ?? GetDefaultTopic<TMessage>();
        var headers = CreateHeaders(message.CorrelationId);

        _logger.LogInformation(
            "Publishing message {MessageType} to topic {Topic} with key {Key} and CorrelationId {CorrelationId}",
            typeof(TMessage).Name, targetTopic, key, message.CorrelationId);

        await _producer.ProduceAsync(targetTopic, message, key, headers, cancellationToken);
    }

    private static string GetDefaultTopic<T>()
    {
        // Convention: TypeName becomes topic name in kebab-case
        var typeName = typeof(T).Name;
        return ConvertToKebabCase(typeName);
    }

    private static string ConvertToKebabCase(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        var result = new System.Text.StringBuilder();
        for (var i = 0; i < value.Length; i++)
        {
            var c = value[i];
            if (char.IsUpper(c) && i > 0)
            {
                result.Append('-');
            }
            result.Append(char.ToLowerInvariant(c));
        }
        return result.ToString();
    }

    private Dictionary<string, string> CreateHeaders(string correlationId)
    {
        return new Dictionary<string, string>
        {
            ["X-Correlation-Id"] = correlationId,
            ["X-Timestamp"] = DateTime.UtcNow.ToString("O")
        };
    }
}
