using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MigrationEngine.Infrastructure.Jobs.Hangfire;

namespace MigrationEngine.Infrastructure.Jobs.Extensions;

public static class JobsExtensions
{
    public static IServiceCollection AddJobs(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHangfireServices(configuration);
        return services;
    }
}
