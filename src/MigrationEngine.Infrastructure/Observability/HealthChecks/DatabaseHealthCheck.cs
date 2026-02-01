using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MigrationEngine.Infrastructure.Persistence;
using MigrationEngine.Infrastructure.Persistence.Context;

namespace MigrationEngine.Infrastructure.Observability.HealthChecks;

/// <summary>
/// Health check for SQL database connectivity.
/// </summary>
public class SqlDatabaseHealthCheck : IHealthCheck
{
    private readonly MigrationDbContext? _context;
    private readonly SqlDatabaseOptions _options;
    private readonly ILogger<SqlDatabaseHealthCheck> _logger;

    public SqlDatabaseHealthCheck(
        IOptions<SqlDatabaseOptions> options,
        ILogger<SqlDatabaseHealthCheck> logger,
        MigrationDbContext? context = null)
    {
        _context = context;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return HealthCheckResult.Healthy("SQL database is disabled by configuration");
        }

        if (_context == null)
        {
            return HealthCheckResult.Unhealthy("SQL database context is not registered");
        }

        try
        {
            var canConnect = await _context.Database.CanConnectAsync(cancellationToken);

            if (canConnect)
            {
                return HealthCheckResult.Healthy($"SQL database ({_options.Provider}) connection is healthy");
            }

            return HealthCheckResult.Unhealthy($"Cannot connect to SQL database ({_options.Provider})");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SQL database health check failed");
            return HealthCheckResult.Unhealthy(
                "SQL database health check failed",
                exception: ex);
        }
    }
}

/// <summary>
/// Health check for NoSQL database connectivity.
/// </summary>
public class NoSqlDatabaseHealthCheck : IHealthCheck
{
    private readonly INoSqlContext? _context;
    private readonly NoSqlDatabaseOptions _options;
    private readonly ILogger<NoSqlDatabaseHealthCheck> _logger;

    public NoSqlDatabaseHealthCheck(
        IOptions<NoSqlDatabaseOptions> options,
        ILogger<NoSqlDatabaseHealthCheck> logger,
        INoSqlContext? context = null)
    {
        _context = context;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return HealthCheckResult.Healthy("NoSQL database is disabled by configuration");
        }

        if (_context == null)
        {
            return HealthCheckResult.Unhealthy("NoSQL database context is not registered");
        }

        try
        {
            var isHealthy = await _context.IsHealthyAsync(cancellationToken);

            if (isHealthy)
            {
                return HealthCheckResult.Healthy($"NoSQL database ({_options.Provider}) connection is healthy");
            }

            return HealthCheckResult.Degraded(
                $"NoSQL database ({_options.Provider}) health check not fully implemented",
                data: new Dictionary<string, object>
                {
                    ["Provider"] = _options.Provider.ToString()
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "NoSQL database health check failed");
            return HealthCheckResult.Unhealthy(
                "NoSQL database health check failed",
                exception: ex);
        }
    }
}
