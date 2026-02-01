using System.Reflection;

namespace MigrationEngine.API.Endpoints;

public static class AdminEndpoints
{
    public static WebApplication MapAdminEndpoints(this WebApplication app)
    {
        var adminGroup = app.MapGroup("/admin")
            .WithTags("Admin");

        // Service info endpoint
        adminGroup.MapGet("/info", () => Results.Ok(new
        {
            service = "MigrationEngine.API",
            version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
            timestamp = DateTime.UtcNow,
            machineName = Environment.MachineName
        }))
        .WithName("GetServiceInfo")
        .WithDescription("Returns service information");

        // Configuration status endpoint (non-sensitive)
        adminGroup.MapGet("/config/status", (IConfiguration configuration) =>
        {
            return Results.Ok(new
            {
                database = new
                {
                    sql = new
                    {
                        enabled = configuration.GetValue<bool>("Database:Sql:Enabled"),
                        provider = configuration["Database:Sql:Provider"],
                        configured = !string.IsNullOrEmpty(configuration["Database:Sql:ConnectionString"])
                    },
                    noSql = new
                    {
                        enabled = configuration.GetValue<bool>("Database:NoSql:Enabled"),
                        provider = configuration["Database:NoSql:Provider"],
                        configured = !string.IsNullOrEmpty(configuration["Database:NoSql:ConnectionString"])
                    }
                },
                kafka = new
                {
                    bootstrapServers = configuration["Kafka:BootstrapServers"],
                    consumerGroup = configuration["Kafka:ConsumerGroup"]
                },
                cache = new
                {
                    enabled = configuration.GetValue<bool>("Cache:Enabled"),
                    instanceName = configuration["Cache:InstanceName"]
                },
                telemetry = new
                {
                    enabled = configuration.GetValue<bool>("Telemetry:Enabled"),
                    serviceName = configuration["Telemetry:ServiceName"]
                },
                features = new
                {
                    hangfireEnabled = configuration.GetValue<bool>("Features:Hangfire:Enabled"),
                    hangfireDashboard = configuration.GetValue<bool>("Features:Hangfire:Dashboard")
                }
            });
        })
        .WithName("GetConfigStatus")
        .WithDescription("Returns non-sensitive configuration status");

        return app;
    }
}
