using Microsoft.Extensions.DependencyInjection;

namespace MigrationEngine.Infrastructure.Observability.HealthChecks;

public static class HealthCheckExtensions
{
    public static IHealthChecksBuilder AddInfrastructureHealthChecks(this IHealthChecksBuilder builder)
    {
        builder
            .AddCheck<SqlDatabaseHealthCheck>("sql-database", tags: ["ready", "db", "sql"])
            .AddCheck<NoSqlDatabaseHealthCheck>("nosql-database", tags: ["ready", "db", "nosql"])
            .AddCheck<KafkaHealthCheck>("kafka", tags: ["ready", "messaging"])
            .AddCheck<RedisHealthCheck>("redis", tags: ["ready", "cache"]);

        return builder;
    }
}
