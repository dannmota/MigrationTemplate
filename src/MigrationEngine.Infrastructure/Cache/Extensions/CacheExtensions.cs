using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Infrastructure.Cache.Sdk;

namespace MigrationEngine.Infrastructure.Cache.Extensions;

public static class CacheExtensions
{
    public static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure cache options
        services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.SectionName));

        // Register cache service
        services.AddSingleton<ICacheService, RedisCacheAdapter>();

        // Register entity-specific cache services
        services.AddScoped<IMigrationJobCacheService, MigrationJobCacheService>();

        return services;
    }
}
