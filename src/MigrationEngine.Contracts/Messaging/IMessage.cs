namespace MigrationEngine.Contracts.Messaging;

/// <summary>
/// Base interface for all messages in the system.
/// </summary>
public interface IMessage
{
    /// <summary>
    /// Message type identifier used for routing (e.g., "CONFIGURE_MIGRATION_COMMAND").
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Unique identifier for tracing the message across services.
    /// </summary>
    string CorrelationId { get; }

    /// <summary>
    /// UTC timestamp when the message was created.
    /// </summary>
    DateTime Timestamp { get; }

    /// <summary>
    /// Partition key for message ordering.
    /// </summary>
    string? PartitionKey { get; }

    /// <summary>
    /// Sort key for ordering within partition.
    /// </summary>
    string? SortKey { get; }

    /// <summary>
    /// Company identifier.
    /// </summary>
    string? CompanyKey { get; }

    /// <summary>
    /// Phase identifier for migration stages.
    /// </summary>
    string? PhaseId { get; }

    /// <summary>
    /// Idempotency key to prevent duplicate processing.
    /// </summary>
    string? IdempotencyKey { get; }
}
