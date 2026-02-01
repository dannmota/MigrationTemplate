namespace MigrationEngine.Infrastructure.Messaging.Kafka;

/// <summary>
/// Configuration options for Kafka messaging.
/// </summary>
public class KafkaOptions
{
    public const string SectionName = "Kafka";

    /// <summary>
    /// Kafka bootstrap servers (comma-separated).
    /// </summary>
    public string BootstrapServers { get; set; } = "localhost:9092";

    /// <summary>
    /// Consumer group ID.
    /// </summary>
    public string ConsumerGroup { get; set; } = "migration-engine-group";

    /// <summary>
    /// Enable auto-commit of offsets.
    /// </summary>
    public bool EnableAutoCommit { get; set; } = false;

    /// <summary>
    /// Auto-commit interval in milliseconds.
    /// </summary>
    public int AutoCommitIntervalMs { get; set; } = 5000;

    /// <summary>
    /// Session timeout in milliseconds.
    /// </summary>
    public int SessionTimeoutMs { get; set; } = 30000;

    /// <summary>
    /// Maximum poll interval in milliseconds.
    /// </summary>
    public int MaxPollIntervalMs { get; set; } = 300000;

    /// <summary>
    /// Whether to enable message key serialization.
    /// </summary>
    public bool EnableKeyPartitioning { get; set; } = true;

    /// <summary>
    /// Default topics to subscribe to on startup.
    /// </summary>
    public List<string> DefaultTopics { get; set; } = new();

    /// <summary>
    /// Additional Kafka configuration properties.
    /// </summary>
    public Dictionary<string, string> AdditionalProperties { get; set; } = new();
}
