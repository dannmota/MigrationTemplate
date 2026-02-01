using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging;

/// <summary>
/// Base record for all messages. Contains common properties.
/// </summary>
public abstract record BaseMessage : IMessage
{
    /// <summary>
    /// Message type identifier used for routing (e.g., "CONFIGURE_MIGRATION_COMMAND").
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Unique identifier for tracing the message across services.
    /// </summary>
    [JsonPropertyName("correlationId")]
    public required string CorrelationId { get; init; }

    /// <summary>
    /// UTC timestamp when the message was created.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Partition key for message ordering.
    /// </summary>
    [JsonPropertyName("partitionKey")]
    public string? PartitionKey { get; init; }

    /// <summary>
    /// Sort key for ordering within partition.
    /// </summary>
    [JsonPropertyName("sortKey")]
    public string? SortKey { get; init; }

    /// <summary>
    /// Company identifier.
    /// </summary>
    [JsonPropertyName("companyKey")]
    public string? CompanyKey { get; init; }

    /// <summary>
    /// Phase identifier for migration stages.
    /// </summary>
    [JsonPropertyName("phaseId")]
    public string? PhaseId { get; init; }

    /// <summary>
    /// Idempotency key to prevent duplicate processing.
    /// </summary>
    [JsonPropertyName("idempotencyKey")]
    public string? IdempotencyKey { get; init; }
}

/// <summary>
/// Envelope used for initial deserialization to extract the message name for routing.
/// </summary>
public record MessageEnvelope
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("correlationId")]
    public string CorrelationId { get; init; } = string.Empty;

    [JsonPropertyName("idempotencyKey")]
    public string? IdempotencyKey { get; init; }
}
