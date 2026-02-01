using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MigrationEngine.Application.Abstractions;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace MigrationEngine.Infrastructure.Observability.OpenTelemetry;

public static class TelemetryExtensions
{
    public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure telemetry options
        services.Configure<TelemetryOptions>(configuration.GetSection(TelemetryOptions.SectionName));

        // Register MigrationMetrics (always available, even if telemetry is disabled)
        services.AddScoped<IMigrationMetrics, MigrationMetrics>();

        var telemetryOptions = configuration.GetSection(TelemetryOptions.SectionName).Get<TelemetryOptions>()
            ?? new TelemetryOptions();

        if (!telemetryOptions.Enabled)
        {
            return services;
        }

        // Build resource
        var resourceBuilder = ResourceBuilder.CreateDefault()
            .AddService(
                serviceName: telemetryOptions.ServiceName,
                serviceVersion: telemetryOptions.ServiceVersion);

        foreach (var attribute in telemetryOptions.ResourceAttributes)
        {
            resourceBuilder.AddAttributes(new[] { new KeyValuePair<string, object>(attribute.Key, attribute.Value) });
        }

        // Add OpenTelemetry
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(telemetryOptions.ServiceName, serviceVersion: telemetryOptions.ServiceVersion))
            .WithTracing(tracing =>
            {
                if (!telemetryOptions.EnableTracing)
                    return;

                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddEntityFrameworkCoreInstrumentation();

                // Add OTLP exporter if configured
                if (!string.IsNullOrEmpty(telemetryOptions.OtlpEndpoint))
                {
                    tracing.AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(telemetryOptions.OtlpEndpoint);
                    });
                }

                // Add console exporter for development
                if (telemetryOptions.EnableConsoleExporter)
                {
                    tracing.AddConsoleExporter();
                }
            })
            .WithMetrics(metrics =>
            {
                if (!telemetryOptions.EnableMetrics)
                    return;

                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();

                // Add OTLP exporter if configured
                if (!string.IsNullOrEmpty(telemetryOptions.OtlpEndpoint))
                {
                    metrics.AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(telemetryOptions.OtlpEndpoint);
                    });
                }

                // Add console exporter for development
                if (telemetryOptions.EnableConsoleExporter)
                {
                    metrics.AddConsoleExporter();
                }
            });

        return services;
    }

    public static ILoggingBuilder AddTelemetryLogging(this ILoggingBuilder logging, IConfiguration configuration)
    {
        var telemetryOptions = configuration.GetSection(TelemetryOptions.SectionName).Get<TelemetryOptions>()
            ?? new TelemetryOptions();

        if (!telemetryOptions.Enabled || !telemetryOptions.EnableLogging)
        {
            return logging;
        }

        logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.IncludeScopes = true;

            if (!string.IsNullOrEmpty(telemetryOptions.OtlpEndpoint))
            {
                options.AddOtlpExporter(exporterOptions =>
                {
                    exporterOptions.Endpoint = new Uri(telemetryOptions.OtlpEndpoint);
                });
            }

            if (telemetryOptions.EnableConsoleExporter)
            {
                options.AddConsoleExporter();
            }
        });

        return logging;
    }
}
