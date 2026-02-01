using MigrationEngine.Domain.Common;

namespace MigrationEngine.Domain.Entities;

/// <summary>
/// Represents a migration job entity.
/// </summary>
public class MigrationJob : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string SourceSystem { get; private set; } = string.Empty;
    public string TargetSystem { get; private set; } = string.Empty;
    public MigrationJobStatus Status { get; private set; } = MigrationJobStatus.Pending;
    public string? CorrelationId { get; private set; }
    public string? CompanyKey { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public int RecordsProcessed { get; private set; }
    public string? ErrorMessage { get; private set; }

    private MigrationJob() { }

    public static MigrationJob Create(
        string name,
        string sourceSystem,
        string targetSystem,
        string correlationId,
        string? companyKey = null)
    {
        return new MigrationJob
        {
            Id = Guid.NewGuid(),
            Name = name,
            SourceSystem = sourceSystem,
            TargetSystem = targetSystem,
            CorrelationId = correlationId,
            CompanyKey = companyKey,
            Status = MigrationJobStatus.Pending
        };
    }

    public void Start()
    {
        Status = MigrationJobStatus.Running;
        StartedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete(int recordsProcessed)
    {
        Status = MigrationJobStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        RecordsProcessed = recordsProcessed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Fail(string errorMessage)
    {
        Status = MigrationJobStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum MigrationJobStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    Cancelled = 4
}
