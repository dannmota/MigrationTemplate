using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MigrationEngine.Infrastructure.Correlation;
using MigrationEngine.Infrastructure.Jobs.Hangfire;

namespace MigrationEngine.Worker.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseWorkerPipeline(this WebApplication app)
    {
        // Add correlation ID middleware
        app.UseMiddleware<CorrelationIdMiddleware>();

        // Configure health check endpoints
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false // Just returns 200 OK
        });

        // Configure Hangfire dashboard (if enabled)
        app.UseHangfireDashboard();

        // Add minimal API for status
        app.MapGet("/", () => Results.Ok(new
        {
            service = "MigrationEngine.Worker",
            status = "running",
            timestamp = DateTime.UtcNow
        }));

        return app;
    }
}
