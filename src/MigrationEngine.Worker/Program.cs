using MigrationEngine.Infrastructure.Observability.OpenTelemetry;
using MigrationEngine.Worker.Extensions;
using MigrationEngine.Worker.IOC;

var builder = WebApplication.CreateBuilder(args);

// Add OpenTelemetry logging
builder.Logging.AddTelemetryLogging(builder.Configuration);

// Add all worker dependencies (centralized in IOC)
builder.Services.AddWorkerDependencies(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseWorkerPipeline();

app.Run();
