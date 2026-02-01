using MigrationEngine.Infrastructure.Correlation;
using MigrationEngine.Infrastructure.Jobs.Hangfire;
using MigrationEngine.Infrastructure.Observability.OpenTelemetry;
using MigrationEngine.API.Endpoints;
using MigrationEngine.API.IOC;

var builder = WebApplication.CreateBuilder(args);

// Add OpenTelemetry logging
builder.Logging.AddTelemetryLogging(builder.Configuration);

// Add OpenAPI/Swagger
builder.Services.AddOpenApi();

// Add all API dependencies (centralized in IOC)
builder.Services.AddApiDependencies(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Add correlation ID middleware
app.UseMiddleware<CorrelationIdMiddleware>();

app.UseHttpsRedirection();

// Map health check endpoints
app.MapHealthEndpoints();

// Map admin endpoints
app.MapAdminEndpoints();

// Configure Hangfire dashboard (if enabled)
app.UseHangfireDashboard();

// Root endpoint
app.MapGet("/", () => Results.Ok(new
{
    service = "MigrationEngine.API",
    status = "running",
    timestamp = DateTime.UtcNow
}));

app.Run();
