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
using MigrationEngine.Worker.Configuration;
using MigrationEngine.Worker.Consumers;
using MigrationEngine.Worker.HostedServices;

namespace MigrationEngine.Worker.IOC;

public static class DependencyInjection
{
    /// <summary>
    /// Registers all services for the Worker application.
    /// </summary>
    public static IServiceCollection AddWorkerDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuration
        services.AddConfiguration(configuration);

        // Application Layer
        services.AddApplicationServices(configuration);

        // Infrastructure Layer
        services.AddInfrastructureServices(configuration);

        // Worker-specific services
        services.AddWorkerServices(configuration);

        return services;
    }

    /// <summary>
    /// Registers strongly-typed configuration options.
    /// </summary>
    private static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AppSettings>(configuration.GetSection(AppSettings.SectionName));
        services.Configure<FeatureSettings>(configuration.GetSection(FeatureSettings.SectionName));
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

    /// <summary>
    /// Registers Worker-specific services.
    /// </summary>
    private static IServiceCollection AddWorkerServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Message Consumers (must be registered before MessageRouter)
        services.AddMessageConsumers();

        // Message Router
        services.AddScoped<IMessageRouter, MessageRouter>();

        // Hosted Services
        services.AddHostedService<KafkaConsumerHostedService>();

        return services;
    }

    /// <summary>
    /// Registers message consumers.
    /// Each consumer handles a specific message "name".
    /// </summary>
    private static IServiceCollection AddMessageConsumers(this IServiceCollection services)
    {
        // Register consumers both as their concrete type and as IMessageConsumer
        // This allows the MessageRouter to discover all consumers

        // Sample consumer (remove in production)
        services.AddScoped<SampleConsumer>();
        services.AddScoped<IMessageConsumer>(sp => sp.GetRequiredService<SampleConsumer>());

        // ConfigureMigrationConsumer - handles CONFIGURE_MIGRATION_COMMAND
        services.AddScoped<ConfigureMigrationConsumer>();
        services.AddScoped<IMessageConsumer>(sp => sp.GetRequiredService<ConfigureMigrationConsumer>());

        // AbortMigrationConsumer - handles ABORT_MIGRATION_COMMAND
        services.AddScoped<AbortMigrationConsumer>();
        services.AddScoped<IMessageConsumer>(sp => sp.GetRequiredService<AbortMigrationConsumer>());

        // TODO: Register your additional message consumers here
        // Example:
        // services.AddScoped<StartMigrationConsumer>();
        // services.AddScoped<IMessageConsumer>(sp => sp.GetRequiredService<StartMigrationConsumer>());

        return services;
    }
}
