using Microsoft.Extensions.DependencyInjection;
using MigrationEngine.Application.Behaviors;
using MigrationEngine.Application.Common;
using MigrationEngine.Application.Services;
using MigrationEngine.Domain.Common;

namespace MigrationEngine.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register CorrelationIdProvider as scoped (one per request/scope)
        services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();

        // Register Application Services
        services.AddScoped<IMigrationJobService, MigrationJobService>();

        // Register MediatR with behaviors from the Contracts assembly
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

            // Add pipeline behaviors in order
            cfg.AddOpenBehavior(typeof(CorrelationIdBehavior<,>));
        });

        return services;
    }
}
