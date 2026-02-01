using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging.Commands;

/// <summary>
/// Command to abort an ongoing migration.
/// </summary>
public record AbortMigrationCommand : BaseMessage, ICommand<AbortMigrationResult>
{
    public const string MessageName = "ABORT_MIGRATION_COMMAND";

    [JsonPropertyName("migrationId")]
    public required string MigrationId { get; init; }

    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonPropertyName("abortedBy")]
    public required string AbortedBy { get; init; }

    [JsonPropertyName("forceAbort")]
    public bool ForceAbort { get; init; }
}

/// <summary>
/// Result of the abort migration command.
/// </summary>
public record AbortMigrationResult(
    bool Success,
    string? Message,
    string? MigrationId,
    DateTime? AbortedAt
);
