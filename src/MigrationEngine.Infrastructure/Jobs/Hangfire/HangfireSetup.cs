using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MigrationEngine.Infrastructure.Persistence;

namespace MigrationEngine.Infrastructure.Jobs.Hangfire;

public static class HangfireSetup
{
    public static IServiceCollection AddHangfireServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure Hangfire options
        services.Configure<HangfireOptions>(configuration.GetSection(HangfireOptions.SectionName));

        var hangfireOptions = configuration.GetSection(HangfireOptions.SectionName).Get<HangfireOptions>()
            ?? new HangfireOptions();

        // Only register Hangfire if enabled
        if (!hangfireOptions.Enabled)
        {
            // Register a no-op scheduler when Hangfire is disabled
            services.AddSingleton<IJobScheduler, NoOpJobScheduler>();
            return services;
        }

        // Get connection string from Hangfire options or fall back to SQL Database options
        var connectionString = hangfireOptions.StorageConnectionString
            ?? configuration.GetSection(SqlDatabaseOptions.SectionName).Get<SqlDatabaseOptions>()?.ConnectionString
            ?? throw new InvalidOperationException("Hangfire storage connection string is not configured.");

        // Add Hangfire services
        services.AddHangfire(config =>
        {
            config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                  .UseSimpleAssemblyNameTypeSerializer()
                  .UseRecommendedSerializerSettings()
                  .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
                  {
                      CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                      SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                      QueuePollInterval = TimeSpan.Zero,
                      UseRecommendedIsolationLevel = true,
                      DisableGlobalLocks = true
                  });
        });

        // Add Hangfire server
        services.AddHangfireServer(options =>
        {
            options.WorkerCount = hangfireOptions.WorkerCount;
            options.Queues = hangfireOptions.Queues;
            if (!string.IsNullOrEmpty(hangfireOptions.ServerName))
            {
                options.ServerName = hangfireOptions.ServerName;
            }
        });

        // Register job scheduler
        services.AddScoped<IJobScheduler, HangfireJobScheduler>();

        return services;
    }

    public static IApplicationBuilder UseHangfireDashboard(this IApplicationBuilder app)
    {
        var hangfireOptions = app.ApplicationServices.GetRequiredService<IOptions<HangfireOptions>>().Value;

        if (hangfireOptions.Enabled && hangfireOptions.Dashboard)
        {
            app.UseHangfireDashboard(hangfireOptions.DashboardPath, new DashboardOptions
            {
                // TODO: Add authorization for production
                // Authorization = new[] { new HangfireAuthorizationFilter() }
            });
        }

        return app;
    }
}

/// <summary>
/// No-op implementation of IJobScheduler for when Hangfire is disabled.
/// </summary>
internal class NoOpJobScheduler : IJobScheduler
{
    public string Enqueue<T>(System.Linq.Expressions.Expression<Action<T>> methodCall) => string.Empty;
    public string Enqueue<T>(System.Linq.Expressions.Expression<Func<T, Task>> methodCall) => string.Empty;
    public string Schedule<T>(System.Linq.Expressions.Expression<Action<T>> methodCall, TimeSpan delay) => string.Empty;
    public string Schedule<T>(System.Linq.Expressions.Expression<Func<T, Task>> methodCall, TimeSpan delay) => string.Empty;
    public string Schedule<T>(System.Linq.Expressions.Expression<Action<T>> methodCall, DateTimeOffset enqueueAt) => string.Empty;
    public void AddOrUpdateRecurring<T>(string recurringJobId, System.Linq.Expressions.Expression<Action<T>> methodCall, string cronExpression) { }
    public void AddOrUpdateRecurring<T>(string recurringJobId, System.Linq.Expressions.Expression<Func<T, Task>> methodCall, string cronExpression) { }
    public void RemoveRecurring(string recurringJobId) { }
    public void TriggerRecurring(string recurringJobId) { }
    public bool Delete(string jobId) => false;
}
