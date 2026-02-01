namespace MigrationEngine.Worker.Configuration;

/// <summary>
/// Strongly-typed root configuration.
/// </summary>
public class AppSettings
{
    public const string SectionName = "App";

    /// <summary>
    /// Application name.
    /// </summary>
    public string Name { get; set; } = "MigrationEngine.Worker";

    /// <summary>
    /// Application environment.
    /// </summary>
    public string Environment { get; set; } = "Development";

    /// <summary>
    /// Enable detailed error messages.
    /// </summary>
    public bool EnableDetailedErrors { get; set; } = false;
}
