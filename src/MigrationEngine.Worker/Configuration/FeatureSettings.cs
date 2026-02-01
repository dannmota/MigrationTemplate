namespace MigrationEngine.Worker.Configuration;

/// <summary>
/// Feature flags configuration.
/// </summary>
public class FeatureSettings
{
    public const string SectionName = "Features";

    /// <summary>
    /// Hangfire feature settings.
    /// </summary>
    public HangfireFeatureSettings Hangfire { get; set; } = new();

    /// <summary>
    /// Kafka consumer feature settings.
    /// </summary>
    public KafkaConsumerFeatureSettings KafkaConsumer { get; set; } = new();
}

/// <summary>
/// Hangfire-specific feature settings.
/// </summary>
public class HangfireFeatureSettings
{
    /// <summary>
    /// Enable Hangfire background job processing.
    /// </summary>
    public bool Enabled { get; set; } = false;

    /// <summary>
    /// Enable Hangfire Dashboard UI.
    /// </summary>
    public bool Dashboard { get; set; } = false;
}

/// <summary>
/// Kafka consumer feature settings.
/// </summary>
public class KafkaConsumerFeatureSettings
{
    /// <summary>
    /// Enable Kafka consumer hosted service.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Topics to consume on startup.
    /// </summary>
    public List<string> Topics { get; set; } = new();
}
