using Microsoft.Extensions.Logging;
using MigrationEngine.Domain.Common;
using MigrationEngine.Infrastructure.Correlation;

namespace MigrationEngine.Infrastructure.Observability.OpenTelemetry;

/// <summary>
/// Log enricher that adds CorrelationId to log entries.
/// </summary>
public class CorrelationIdEnricher : ILoggerProvider
{
    public ILogger CreateLogger(string categoryName)
    {
        return new CorrelationIdLogger(categoryName);
    }

    public void Dispose()
    {
    }

    private class CorrelationIdLogger : ILogger
    {
        private readonly string _categoryName;

        public CorrelationIdLogger(string categoryName)
        {
            _categoryName = categoryName;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            // This enricher doesn't actually log - it's used to add correlation ID to existing logs
            // The actual enrichment happens through the scope in middleware/behaviors
        }
    }
}

/// <summary>
/// Extension methods for correlation ID enrichment in logging.
/// </summary>
public static class CorrelationIdLoggingExtensions
{
    /// <summary>
    /// Begins a logging scope with the current correlation ID.
    /// </summary>
    public static IDisposable? BeginCorrelationIdScope(this ILogger logger)
    {
        var correlationId = CorrelationIdAccessor.GetOrCreate();
        return logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId
        });
    }

    /// <summary>
    /// Begins a logging scope with the specified correlation ID.
    /// </summary>
    public static IDisposable? BeginCorrelationIdScope(this ILogger logger, string correlationId)
    {
        return logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId
        });
    }

    /// <summary>
    /// Begins a logging scope using the correlation ID provider.
    /// </summary>
    public static IDisposable? BeginCorrelationIdScope(this ILogger logger, ICorrelationIdProvider provider)
    {
        return logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = provider.CorrelationId
        });
    }
}
