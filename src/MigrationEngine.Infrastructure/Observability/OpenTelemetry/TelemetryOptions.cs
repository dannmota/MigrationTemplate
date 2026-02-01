namespace MigrationEngine.Infrastructure.Observability.OpenTelemetry;

/// <summary>
/// Configuration options for OpenTelemetry observability.
/// </summary>
public class TelemetryOptions
{
    public const string SectionName = "Telemetry";

    /// <summary>
    /// Enable OpenTelemetry instrumentation.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Service name for telemetry identification.
    /// </summary>
    public string ServiceName { get; set; } = "MigrationEngine";

    /// <summary>
    /// Service version.
    /// </summary>
    public string ServiceVersion { get; set; } = "1.0.0";

    /// <summary>
    /// OTLP exporter endpoint.
    /// </summary>
    public string? OtlpEndpoint { get; set; }

    /// <summary>
    /// Enable console exporter (development only).
    /// </summary>
    public bool EnableConsoleExporter { get; set; } = false;

    /// <summary>
    /// Enable tracing.
    /// </summary>
    public bool EnableTracing { get; set; } = true;

    /// <summary>
    /// Enable metrics.
    /// </summary>
    public bool EnableMetrics { get; set; } = true;

    /// <summary>
    /// Enable logging integration.
    /// </summary>
    public bool EnableLogging { get; set; } = true;

    /// <summary>
    /// Sampling ratio (0.0 to 1.0).
    /// </summary>
    public double SamplingRatio { get; set; } = 1.0;

    /// <summary>
    /// Additional resource attributes.
    /// </summary>
    public Dictionary<string, string> ResourceAttributes { get; set; } = new();
}
