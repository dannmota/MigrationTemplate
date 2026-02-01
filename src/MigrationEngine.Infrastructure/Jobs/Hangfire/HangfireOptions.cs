namespace MigrationEngine.Infrastructure.Jobs.Hangfire;

/// <summary>
/// Configuration options for Hangfire background jobs.
/// </summary>
public class HangfireOptions
{
    public const string SectionName = "Features:Hangfire";

    /// <summary>
    /// Enable Hangfire background job processing.
    /// </summary>
    public bool Enabled { get; set; } = false;

    /// <summary>
    /// Enable Hangfire Dashboard UI.
    /// </summary>
    public bool Dashboard { get; set; } = false;

    /// <summary>
    /// Dashboard URL path.
    /// </summary>
    public string DashboardPath { get; set; } = "/hangfire";

    /// <summary>
    /// Number of worker threads.
    /// </summary>
    public int WorkerCount { get; set; } = Environment.ProcessorCount;

    /// <summary>
    /// Storage connection string (uses Database.ConnectionString if not specified).
    /// </summary>
    public string? StorageConnectionString { get; set; }

    /// <summary>
    /// Queue names to process.
    /// </summary>
    public string[] Queues { get; set; } = ["default", "critical"];

    /// <summary>
    /// Server name (for identification in dashboard).
    /// </summary>
    public string? ServerName { get; set; }

    /// <summary>
    /// Retry attempts for failed jobs.
    /// </summary>
    public int RetryAttempts { get; set; } = 3;
}
