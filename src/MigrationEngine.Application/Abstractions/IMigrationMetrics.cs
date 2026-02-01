using System.Diagnostics;

namespace MigrationEngine.Application.Abstractions;

/// <summary>
/// Interface for migration metrics and tracing.
/// </summary>
public interface IMigrationMetrics
{
    void RecordJobCreated(string sourceSystem, string targetSystem, string? companyKey = null);
    void RecordJobCompleted(string sourceSystem, string targetSystem, int recordsProcessed, TimeSpan duration, string? companyKey = null);
    void RecordJobFailed(string sourceSystem, string targetSystem, string errorType, string? companyKey = null);
    void RecordKafkaMessageConsumed(string topic, string messageType);
    void RecordKafkaMessagePublished(string topic, string messageType);
    void RecordCacheHit(string cacheType);
    void RecordCacheMiss(string cacheType);
    void RecordMessageProcessingDuration(string messageType, TimeSpan duration);
    Activity? StartActivity(string name, ActivityKind kind = ActivityKind.Internal);
    IDisposable BeginOperation(string operationName);
}
