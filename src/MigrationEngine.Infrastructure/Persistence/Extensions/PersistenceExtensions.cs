using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MigrationEngine.Application.Abstractions;
using MigrationEngine.Infrastructure.Persistence.Context;
using MigrationEngine.Infrastructure.Persistence.Context.Sdk;
using MigrationEngine.Infrastructure.Persistence.Repositories;

namespace MigrationEngine.Infrastructure.Persistence.Extensions;

public static class PersistenceExtensions
{
    /// <summary>
    /// Adds persistence services. Supports running SQL and NoSQL databases simultaneously.
    /// </summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure options
        services.Configure<SqlDatabaseOptions>(configuration.GetSection(SqlDatabaseOptions.SectionName));
        services.Configure<NoSqlDatabaseOptions>(configuration.GetSection(NoSqlDatabaseOptions.SectionName));

        // Add SQL Database if enabled
        var sqlOptions = configuration.GetSection(SqlDatabaseOptions.SectionName).Get<SqlDatabaseOptions>();
        if (sqlOptions?.Enabled == true)
        {
            services.AddSqlDatabase(sqlOptions);
        }

        // Add NoSQL Database if enabled
        var noSqlOptions = configuration.GetSection(NoSqlDatabaseOptions.SectionName).Get<NoSqlDatabaseOptions>();
        if (noSqlOptions?.Enabled == true)
        {
            services.AddNoSqlDatabase(noSqlOptions);
        }

        return services;
    }

    /// <summary>
    /// Registers SQL database context based on provider.
    /// </summary>
    private static IServiceCollection AddSqlDatabase(this IServiceCollection services, SqlDatabaseOptions options)
    {
        switch (options.Provider)
        {
            case SqlProvider.SqlServer:
                services.AddDbContext<MigrationDbContext>(dbOptions =>
                {
                    dbOptions.UseSqlServer(options.ConnectionString, sqlOptions =>
                    {
                        sqlOptions.CommandTimeout(options.CommandTimeout);
                        sqlOptions.EnableRetryOnFailure(3);
                    });

                    ConfigureDbContext(dbOptions, options);
                });
                break;

            case SqlProvider.PostgreSql:
                services.AddDbContext<MigrationDbContext>(dbOptions =>
                {
                    dbOptions.UseNpgsql(options.ConnectionString, npgsqlOptions =>
                    {
                        npgsqlOptions.CommandTimeout(options.CommandTimeout);
                        npgsqlOptions.EnableRetryOnFailure(3);
                    });

                    ConfigureDbContext(dbOptions, options);
                });
                break;

            case SqlProvider.InMemory:
                services.AddDbContext<MigrationDbContext>(dbOptions =>
                {
                    dbOptions.UseInMemoryDatabase("MigrationEngine");

                    if (options.EnableDetailedErrors)
                        dbOptions.EnableDetailedErrors();
                });
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(options.Provider),
                    $"Unsupported SQL provider: {options.Provider}");
        }

        // Register ISqlContext
        services.AddScoped<ISqlContext>(sp => sp.GetRequiredService<MigrationDbContext>());

        // Register SQL Repositories
        services.AddScoped<IMigrationJobRepository, MigrationJobRepository>();

        return services;
    }

    /// <summary>
    /// Registers NoSQL database context based on provider.
    /// </summary>
    private static IServiceCollection AddNoSqlDatabase(this IServiceCollection services, NoSqlDatabaseOptions options)
    {
        switch (options.Provider)
        {
            case NoSqlProvider.DynamoDb:
                services.AddSingleton<IDynamoContext, DynamoDbContextAdapter>();
                services.AddSingleton<INoSqlContext>(sp => sp.GetRequiredService<IDynamoContext>());
                // Register NoSQL Repositories
                services.AddScoped<IMigrationJobNoSqlRepository, MigrationJobNoSqlRepository>();
                break;

            case NoSqlProvider.MongoDb:
                // TODO: Implement MongoDB context registration
                // services.AddSingleton<IMongoContext, MongoDbContextAdapter>();
                // services.AddSingleton<INoSqlContext>(sp => sp.GetRequiredService<IMongoContext>());
                throw new NotImplementedException(
                    "MongoDB is not yet implemented. Add your MongoDB adapter and register it here.");

            case NoSqlProvider.CosmosDb:
                // TODO: Implement CosmosDB context registration
                // services.AddSingleton<ICosmosContext, CosmosDbContextAdapter>();
                // services.AddSingleton<INoSqlContext>(sp => sp.GetRequiredService<ICosmosContext>());
                throw new NotImplementedException(
                    "CosmosDB is not yet implemented. Add your CosmosDB adapter and register it here.");

            default:
                throw new ArgumentOutOfRangeException(nameof(options.Provider),
                    $"Unsupported NoSQL provider: {options.Provider}");
        }

        return services;
    }

    private static void ConfigureDbContext(DbContextOptionsBuilder options, SqlDatabaseOptions sqlOptions)
    {
        if (sqlOptions.EnableSensitiveDataLogging)
            options.EnableSensitiveDataLogging();

        if (sqlOptions.EnableDetailedErrors)
            options.EnableDetailedErrors();
    }
}
