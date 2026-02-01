using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging.Events;

// =============================================================================
// SAMPLE EVENT - Use this as a template for creating new events
// =============================================================================
//
// Events represent something that has happened in the system. They should:
// - Have Name ending with "_EVENT" (e.g., "MIGRATION_COMPLETED_EVENT")
// - Extend BaseMessage and implement IEvent
// - Be immutable (use records with init properties)
// - Include the entity ID that was affected
//
// Example usage:
//
// public record MigrationCompletedEvent : BaseMessage, IEvent
// {
//     public const string MessageName = "MIGRATION_COMPLETED_EVENT";
//
//     [JsonPropertyName("migrationId")]
//     public required string MigrationId { get; init; }
//
//     [JsonPropertyName("recordsProcessed")]
//     public required int RecordsProcessed { get; init; }
//
//     [JsonPropertyName("duration")]
//     public required TimeSpan Duration { get; init; }
// }
//
// =============================================================================

/// <summary>
/// Sample event demonstrating the pattern. Remove or replace in production.
/// </summary>
public record SampleEvent : BaseMessage, IEvent
{
    public const string MessageName = "SAMPLE_EVENT";

    [JsonPropertyName("entityId")]
    public Guid EntityId { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }
}
