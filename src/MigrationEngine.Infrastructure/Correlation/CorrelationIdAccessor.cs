namespace MigrationEngine.Infrastructure.Correlation;

/// <summary>
/// Provides access to the CorrelationId using AsyncLocal for automatic propagation across async flows.
/// </summary>
public static class CorrelationIdAccessor
{
    private static readonly AsyncLocal<string?> _correlationId = new();

    /// <summary>
    /// Gets or sets the current CorrelationId.
    /// </summary>
    public static string? CorrelationId
    {
        get => _correlationId.Value;
        set => _correlationId.Value = value;
    }

    /// <summary>
    /// Gets the current CorrelationId or generates a new one if not set.
    /// </summary>
    public static string GetOrCreate()
    {
        if (string.IsNullOrEmpty(_correlationId.Value))
        {
            _correlationId.Value = Guid.NewGuid().ToString();
        }
        return _correlationId.Value;
    }

    /// <summary>
    /// Clears the current CorrelationId.
    /// </summary>
    public static void Clear()
    {
        _correlationId.Value = null;
    }
}
