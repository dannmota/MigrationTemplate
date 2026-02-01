using MigrationEngine.Application.Abstractions;
using MigrationEngine.Application.Common;
using MigrationEngine.Domain.Common;
using MigrationEngine.Infrastructure.Cache;
using MigrationEngine.Infrastructure.Cache.Extensions;
using MigrationEngine.Infrastructure.Jobs.Extensions;
using MigrationEngine.Infrastructure.Jobs.Hangfire;
using MigrationEngine.Infrastructure.Messaging.Extensions;
using MigrationEngine.Infrastructure.Messaging.Kafka;
using MigrationEngine.Infrastructure.Observability.HealthChecks;
using MigrationEngine.Infrastructure.Observability.OpenTelemetry;
using MigrationEngine.Infrastructure.Persistence;
using MigrationEngine.Infrastructure.Persistence.Extensions;

namespace MigrationEngine.API.IOC;

public static class DependencyInjection
{
    /// <summary>
    /// Registers all services for the API application.
    /// </summary>
    public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuration
        services.AddConfiguration(configuration);

        // Application Layer
        services.AddApplicationServices(configuration);

        // Infrastructure Layer
        services.AddInfrastructureServices(configuration);

        return services;
    }

    /// <summary>
    /// Registers strongly-typed configuration options.
    /// </summary>
    private static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));
        services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.SectionName));
        services.Configure<SqlDatabaseOptions>(configuration.GetSection(SqlDatabaseOptions.SectionName));
        services.Configure<NoSqlDatabaseOptions>(configuration.GetSection(NoSqlDatabaseOptions.SectionName));
        services.Configure<HangfireOptions>(configuration.GetSection(HangfireOptions.SectionName));
        services.Configure<TelemetryOptions>(configuration.GetSection(TelemetryOptions.SectionName));

        return services;
    }

    /// <summary>
    /// Registers Application layer services.
    /// </summary>
    private static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // CorrelationId Provider (scoped - one per request)
        services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();

        // MediatR with behaviors
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(MigrationEngine.Application.DependencyInjection).Assembly);
            cfg.AddOpenBehavior(typeof(MigrationEngine.Application.Behaviors.CorrelationIdBehavior<,>));
        });

        return services;
    }

    /// <summary>
    /// Registers Infrastructure layer services.
    /// </summary>
    private static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Messaging (Kafka)
        services.AddMessaging(configuration);

        // Caching (Redis)
        services.AddCaching(configuration);

        // Persistence (SQL + NoSQL - can run simultaneously)
        services.AddPersistence(configuration);

        // Background Jobs (Hangfire - feature flag controlled)
        services.AddJobs(configuration);

        // Observability (OpenTelemetry)
        services.AddTelemetry(configuration);

        // Health Checks
        services.AddHealthChecks()
            .AddInfrastructureHealthChecks();

        return services;
    }
}
