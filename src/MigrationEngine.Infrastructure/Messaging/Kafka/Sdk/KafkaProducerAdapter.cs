using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MigrationEngine.Infrastructure.Correlation;

namespace MigrationEngine.Infrastructure.Messaging.Kafka.Sdk;

/// <summary>
/// Adapter for Kafka producer operations.
/// TODO: Replace the implementation with your company's Kafka SDK.
/// </summary>
public class KafkaProducerAdapter : IKafkaProducer, IDisposable
{
    private readonly KafkaOptions _options;
    private readonly ILogger<KafkaProducerAdapter> _logger;

    public KafkaProducerAdapter(
        IOptions<KafkaOptions> options,
        ILogger<KafkaProducerAdapter> logger)
    {
        _options = options.Value;
        _logger = logger;

        // TODO: Initialize your company's Kafka producer SDK here
        // Example:
        // _producer = new YourKafkaProducer(new ProducerConfig
        // {
        //     BootstrapServers = _options.BootstrapServers
        // });
    }

    public Task ProduceAsync<TMessage>(
        string topic,
        TMessage message,
        string? key = null,
        IDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default) where TMessage : class
    {
        var correlationId = CorrelationIdAccessor.GetOrCreate();

        // Ensure CorrelationId is in headers
        headers ??= new Dictionary<string, string>();
        headers.TryAdd("X-Correlation-Id", correlationId);

        var messageBytes = JsonSerializer.SerializeToUtf8Bytes(message);

        _logger.LogDebug(
            "Producing message to topic {Topic} with CorrelationId {CorrelationId}",
            topic, correlationId);

        // TODO: Implement actual Kafka produce logic
        // Example:
        // await _producer.ProduceAsync(topic, new Message<string, byte[]>
        // {
        //     Key = key,
        //     Value = messageBytes,
        //     Headers = ConvertHeaders(headers)
        // }, cancellationToken);

        throw new NotImplementedException(
            "KafkaProducerAdapter.ProduceAsync is not implemented. " +
            "Replace this with your company's Kafka SDK implementation.");
    }

    public Task ProduceAsync(
        string topic,
        byte[] value,
        string? key = null,
        IDictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default)
    {
        var correlationId = CorrelationIdAccessor.GetOrCreate();

        headers ??= new Dictionary<string, string>();
        headers.TryAdd("X-Correlation-Id", correlationId);

        _logger.LogDebug(
            "Producing raw message to topic {Topic} with CorrelationId {CorrelationId}",
            topic, correlationId);

        // TODO: Implement actual Kafka produce logic
        throw new NotImplementedException(
            "KafkaProducerAdapter.ProduceAsync is not implemented. " +
            "Replace this with your company's Kafka SDK implementation.");
    }

    public void Dispose()
    {
        // TODO: Dispose your Kafka producer here
        // _producer?.Dispose();
    }
}
