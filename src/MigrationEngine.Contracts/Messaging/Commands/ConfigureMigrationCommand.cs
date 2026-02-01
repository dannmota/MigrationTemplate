using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging.Commands;

/// <summary>
/// Command to configure a new migration.
/// </summary>
public record ConfigureMigrationCommand : BaseMessage, ICommand<ConfigureMigrationResult>
{
    public const string MessageName = "CONFIGURE_MIGRATION_COMMAND";

    [JsonPropertyName("migrationId")]
    public required string MigrationId { get; init; }

    [JsonPropertyName("sourceSystem")]
    public required string SourceSystem { get; init; }

    [JsonPropertyName("targetSystem")]
    public required string TargetSystem { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("scheduledAt")]
    public DateTime? ScheduledAt { get; init; }
}

/// <summary>
/// Result of the configure migration command.
/// </summary>
public record ConfigureMigrationResult(
    bool Success,
    string? Message,
    string? MigrationId
);
