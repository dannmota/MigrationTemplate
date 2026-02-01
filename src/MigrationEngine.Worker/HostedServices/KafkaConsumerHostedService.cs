using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MigrationEngine.Contracts.Messaging;
using MigrationEngine.Domain.Common;
using MigrationEngine.Infrastructure.Correlation;
using MigrationEngine.Infrastructure.Messaging.Kafka;
using MigrationEngine.Worker.Configuration;
using MigrationEngine.Worker.Consumers;

namespace MigrationEngine.Worker.HostedServices;

/// <summary>
/// Background service that consumes messages from Kafka and routes them to the appropriate consumers.
/// </summary>
public class KafkaConsumerHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IKafkaConsumer _consumer;
    private readonly FeatureSettings _featureSettings;
    private readonly KafkaOptions _kafkaOptions;
    private readonly ILogger<KafkaConsumerHostedService> _logger;

    public KafkaConsumerHostedService(
        IServiceProvider serviceProvider,
        IKafkaConsumer consumer,
        IOptions<FeatureSettings> featureSettings,
        IOptions<KafkaOptions> kafkaOptions,
        ILogger<KafkaConsumerHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _consumer = consumer;
        _featureSettings = featureSettings.Value;
        _kafkaOptions = kafkaOptions.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_featureSettings.KafkaConsumer.Enabled)
        {
            _logger.LogInformation("Kafka consumer is disabled by configuration");
            return;
        }

        var topics = _featureSettings.KafkaConsumer.Topics.Count > 0
            ? _featureSettings.KafkaConsumer.Topics.ToArray()
            : _kafkaOptions.DefaultTopics.ToArray();

        if (topics.Length == 0)
        {
            _logger.LogWarning("No topics configured for Kafka consumer");
            return;
        }

        _logger.LogInformation("Starting Kafka consumer for topics: {Topics}", string.Join(", ", topics));

        try
        {
            _consumer.Subscribe(topics);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ConsumeAndRouteMessageAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error consuming message from Kafka");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
        }
        finally
        {
            _consumer.Close();
            _logger.LogInformation("Kafka consumer stopped");
        }
    }

    private async Task ConsumeAndRouteMessageAsync(CancellationToken cancellationToken)
    {
        // 1. Consume raw message from Kafka
        // TODO: Implement in KafkaConsumerAdapter - this will return the raw JSON string
        // var consumeResult = await _consumer.ConsumeAsync<string>(cancellationToken);
        // if (consumeResult == null) return;
        // var messageJson = consumeResult.Message;
        // var topic = consumeResult.Topic;

        // PLACEHOLDER: Remove when SDK is implemented
        _logger.LogDebug("KafkaConsumerHostedService waiting for SDK implementation...");
        await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
        string? messageJson = null; // Will come from consumeResult.Message
        string? topic = null; // Will come from consumeResult.Topic
        if (messageJson == null) return;
        // END PLACEHOLDER

        await ProcessMessageAsync(messageJson, topic, cancellationToken);
    }

    private async Task ProcessMessageAsync(string messageJson, string? topic, CancellationToken cancellationToken)
    {
        // Create a new scope for this message processing
        using var scope = _serviceProvider.CreateScope();

        try
        {
            // Extract CorrelationId from message envelope and set it for this scope
            var correlationId = ExtractAndSetCorrelationId(messageJson, scope);

            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId
            }))
            {
                _logger.LogInformation(
                    "Processing message from topic {Topic} with CorrelationId: {CorrelationId}",
                    topic,
                    correlationId);

                // Route to the appropriate consumer based on message "name"
                var router = scope.ServiceProvider.GetRequiredService<IMessageRouter>();
                var handled = await router.RouteAsync(messageJson, cancellationToken);

                if (!handled)
                {
                    _logger.LogWarning(
                        "Message from topic {Topic} was not handled. Check if a consumer is registered.",
                        topic);
                }
            }

            // Commit the offset after successful processing
            // await _consumer.CommitAsync(cancellationToken);
        }
        finally
        {
            // Clear the correlation ID after processing
            CorrelationIdAccessor.Clear();
        }
    }

    private string ExtractAndSetCorrelationId(string messageJson, IServiceScope scope)
    {
        string correlationId;

        try
        {
            var envelope = System.Text.Json.JsonSerializer.Deserialize<MessageEnvelope>(messageJson);
            correlationId = !string.IsNullOrEmpty(envelope?.CorrelationId)
                ? envelope.CorrelationId
                : Guid.NewGuid().ToString();
        }
        catch
        {
            correlationId = Guid.NewGuid().ToString();
        }

        // Set in AsyncLocal for background tasks
        CorrelationIdAccessor.CorrelationId = correlationId;

        // Set in scoped provider for DI-resolved services
        var correlationIdProvider = scope.ServiceProvider.GetRequiredService<ICorrelationIdProvider>();
        correlationIdProvider.SetCorrelationId(correlationId);

        return correlationId;
    }
}
