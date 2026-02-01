using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging.Commands;

// =============================================================================
// SAMPLE COMMAND - Use this as a template for creating new commands
// =============================================================================
//
// Commands represent intentions to change the system state. They should:
// - Have Name ending with "_COMMAND" (e.g., "CONFIGURE_MIGRATION_COMMAND")
// - Extend BaseMessage and implement ICommand or ICommand<TResponse>
// - Be immutable (use records with init properties)
//
// Example usage:
//
// public record ConfigureMigrationCommand : BaseMessage, ICommand<ConfigureResult>
// {
//     public const string MessageName = "CONFIGURE_MIGRATION_COMMAND";
//
//     [JsonPropertyName("migrationId")]
//     public required string MigrationId { get; init; }
//
//     [JsonPropertyName("sourceSystem")]
//     public required string SourceSystem { get; init; }
//
//     [JsonPropertyName("targetSystem")]
//     public required string TargetSystem { get; init; }
// }
//
// =============================================================================

/// <summary>
/// Sample command demonstrating the pattern. Remove or replace in production.
/// </summary>
public record SampleCommand : BaseMessage, ICommand<SampleCommandResult>
{
    public const string MessageName = "SAMPLE_COMMAND";

    [JsonPropertyName("data")]
    public string? Data { get; init; }
}

/// <summary>
/// Sample command result. Remove or replace in production.
/// </summary>
public record SampleCommandResult(bool Success, string? Message);
