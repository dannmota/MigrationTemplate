using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging.Events;

/// <summary>
/// Event published when a new migration job is created.
/// </summary>
public record MigrationJobCreatedEvent : BaseMessage, IEvent
{
    public const string MessageName = "MIGRATION_JOB_CREATED_EVENT";

    [JsonPropertyName("migrationJobId")]
    public required Guid MigrationJobId { get; init; }

    [JsonPropertyName("jobName")]
    public required string JobName { get; init; }

    [JsonPropertyName("sourceSystem")]
    public required string SourceSystem { get; init; }

    [JsonPropertyName("targetSystem")]
    public required string TargetSystem { get; init; }

    // CompanyKey is inherited from BaseMessage
}
