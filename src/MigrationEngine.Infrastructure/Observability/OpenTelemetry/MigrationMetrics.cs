using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.Extensions.Logging;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Domain.Common;

namespace MigrationEngine.Infrastructure.Observability.OpenTelemetry;

/// <summary>
/// Custom metrics for Migration Engine operations.
/// Demonstrates OpenTelemetry metrics with CorrelationId.
/// </summary>
public class MigrationMetrics : IMigrationMetrics
{
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MigrationMetrics> _logger;

    // Meters and Instruments
    private static readonly Meter Meter = new("MigrationEngine", "1.0.0");

    // Counters
    private static readonly Counter<long> JobsCreatedCounter =
        Meter.CreateCounter<long>("migration.jobs.created", "jobs", "Number of migration jobs created");

    private static readonly Counter<long> JobsCompletedCounter =
        Meter.CreateCounter<long>("migration.jobs.completed", "jobs", "Number of migration jobs completed");

    private static readonly Counter<long> JobsFailedCounter =
        Meter.CreateCounter<long>("migration.jobs.failed", "jobs", "Number of migration jobs failed");

    private static readonly Counter<long> RecordsProcessedCounter =
        Meter.CreateCounter<long>("migration.records.processed", "records", "Number of records processed");

    private static readonly Counter<long> KafkaMessagesConsumedCounter =
        Meter.CreateCounter<long>("migration.kafka.messages.consumed", "messages", "Number of Kafka messages consumed");

    private static readonly Counter<long> KafkaMessagesPublishedCounter =
        Meter.CreateCounter<long>("migration.kafka.messages.published", "messages", "Number of Kafka messages published");

    private static readonly Counter<long> CacheHitsCounter =
        Meter.CreateCounter<long>("migration.cache.hits", "hits", "Number of cache hits");

    private static readonly Counter<long> CacheMissesCounter =
        Meter.CreateCounter<long>("migration.cache.misses", "misses", "Number of cache misses");

    // Histograms
    private static readonly Histogram<double> JobDurationHistogram =
        Meter.CreateHistogram<double>("migration.job.duration", "seconds", "Duration of migration jobs");

    private static readonly Histogram<double> MessageProcessingDurationHistogram =
        Meter.CreateHistogram<double>("migration.message.processing.duration", "seconds", "Duration of message processing");

    // Activity Source for Tracing
    public static readonly ActivitySource ActivitySource = new("MigrationEngine", "1.0.0");

    public MigrationMetrics(
        ICorrelationIdProvider correlationIdProvider,
        ILogger<MigrationMetrics> logger)
    {
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    /// <summary>
    /// Records a new job creation.
    /// </summary>
    public void RecordJobCreated(string sourceSystem, string targetSystem, string? companyKey = null)
    {
        var tags = CreateBaseTags(sourceSystem, targetSystem, companyKey);

        JobsCreatedCounter.Add(1, tags);

        _logger.LogDebug(
            "[METRICS] Job created. Source: {Source}, Target: {Target}, CorrelationId: {CorrelationId}",
            sourceSystem, targetSystem, _correlationIdProvider.CorrelationId);
    }

    /// <summary>
    /// Records a job completion.
    /// </summary>
    public void RecordJobCompleted(string sourceSystem, string targetSystem, int recordsProcessed, TimeSpan duration, string? companyKey = null)
    {
        var tags = CreateBaseTags(sourceSystem, targetSystem, companyKey);

        JobsCompletedCounter.Add(1, tags);
        RecordsProcessedCounter.Add(recordsProcessed, tags);
        JobDurationHistogram.Record(duration.TotalSeconds, tags);

        _logger.LogInformation(
            "[METRICS] Job completed. Records: {Records}, Duration: {Duration}s, CorrelationId: {CorrelationId}",
            recordsProcessed, duration.TotalSeconds, _correlationIdProvider.CorrelationId);
    }

    /// <summary>
    /// Records a job failure.
    /// </summary>
    public void RecordJobFailed(string sourceSystem, string targetSystem, string errorType, string? companyKey = null)
    {
        var tags = CreateBaseTags(sourceSystem, targetSystem, companyKey);
        tags.Add(new KeyValuePair<string, object?>("error.type", errorType));

        JobsFailedCounter.Add(1, tags);

        _logger.LogWarning(
            "[METRICS] Job failed. Error: {ErrorType}, CorrelationId: {CorrelationId}",
            errorType, _correlationIdProvider.CorrelationId);
    }

    /// <summary>
    /// Records a Kafka message consumption.
    /// </summary>
    public void RecordKafkaMessageConsumed(string topic, string messageType)
    {
        var tags = new TagList
        {
            { "topic", topic },
            { "message.type", messageType },
            { "correlation.id", _correlationIdProvider.CorrelationId }
        };

        KafkaMessagesConsumedCounter.Add(1, tags);
    }

    /// <summary>
    /// Records a Kafka message publication.
    /// </summary>
    public void RecordKafkaMessagePublished(string topic, string messageType)
    {
        var tags = new TagList
        {
            { "topic", topic },
            { "message.type", messageType },
            { "correlation.id", _correlationIdProvider.CorrelationId }
        };

        KafkaMessagesPublishedCounter.Add(1, tags);
    }

    /// <summary>
    /// Records a cache hit.
    /// </summary>
    public void RecordCacheHit(string cacheType)
    {
        var tags = new TagList
        {
            { "cache.type", cacheType },
            { "correlation.id", _correlationIdProvider.CorrelationId }
        };

        CacheHitsCounter.Add(1, tags);
    }

    /// <summary>
    /// Records a cache miss.
    /// </summary>
    public void RecordCacheMiss(string cacheType)
    {
        var tags = new TagList
        {
            { "cache.type", cacheType },
            { "correlation.id", _correlationIdProvider.CorrelationId }
        };

        CacheMissesCounter.Add(1, tags);
    }

    /// <summary>
    /// Records message processing duration.
    /// </summary>
    public void RecordMessageProcessingDuration(string messageType, TimeSpan duration)
    {
        var tags = new TagList
        {
            { "message.type", messageType },
            { "correlation.id", _correlationIdProvider.CorrelationId }
        };

        MessageProcessingDurationHistogram.Record(duration.TotalSeconds, tags);
    }

    /// <summary>
    /// Starts a new activity (span) for tracing.
    /// </summary>
    public Activity? StartActivity(string name, ActivityKind kind = ActivityKind.Internal)
    {
        var activity = ActivitySource.StartActivity(name, kind);

        if (activity != null)
        {
            activity.SetTag("correlation.id", _correlationIdProvider.CorrelationId);
        }

        return activity;
    }

    /// <summary>
    /// Creates an operation scope with automatic duration recording.
    /// </summary>
    public IDisposable BeginOperation(string operationName)
    {
        return new OperationScope(this, operationName, _correlationIdProvider.CorrelationId, _logger);
    }

    private TagList CreateBaseTags(string sourceSystem, string targetSystem, string? companyKey)
    {
        var tags = new TagList
        {
            { "source.system", sourceSystem },
            { "target.system", targetSystem },
            { "correlation.id", _correlationIdProvider.CorrelationId }
        };

        if (!string.IsNullOrEmpty(companyKey))
        {
            tags.Add("company.key", companyKey);
        }

        return tags;
    }

    /// <summary>
    /// Disposable scope for tracking operation duration.
    /// </summary>
    private class OperationScope : IDisposable
    {
        private readonly MigrationMetrics _metrics;
        private readonly string _operationName;
        private readonly string _correlationId;
        private readonly ILogger _logger;
        private readonly Stopwatch _stopwatch;
        private readonly Activity? _activity;

        public OperationScope(MigrationMetrics metrics, string operationName, string correlationId, ILogger logger)
        {
            _metrics = metrics;
            _operationName = operationName;
            _correlationId = correlationId;
            _logger = logger;
            _stopwatch = Stopwatch.StartNew();
            _activity = ActivitySource.StartActivity(operationName);
            _activity?.SetTag("correlation.id", correlationId);

            _logger.LogDebug(
                "[TRACE] Starting operation: {Operation}, CorrelationId: {CorrelationId}",
                operationName, correlationId);
        }

        public void Dispose()
        {
            _stopwatch.Stop();
            _activity?.Dispose();

            _logger.LogDebug(
                "[TRACE] Completed operation: {Operation}, Duration: {Duration}ms, CorrelationId: {CorrelationId}",
                _operationName, _stopwatch.ElapsedMilliseconds, _correlationId);
        }
    }
}

