using Microsoft.EntityFrameworkCore;
using MigrationEngine.Domain.Entities;

namespace MigrationEngine.Infrastructure.Persistence.Context;

/// <summary>
/// Entity Framework Core DbContext for the Migration Engine.
/// </summary>
public class MigrationDbContext : DbContext, ISqlContext
{
    public MigrationDbContext(DbContextOptions<MigrationDbContext> options) : base(options)
    {
    }

    public DbSet<MigrationJob> MigrationJobs => Set<MigrationJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MigrationDbContext).Assembly);

        // MigrationJob entity configuration
        modelBuilder.Entity<MigrationJob>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.SourceSystem).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TargetSystem).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CorrelationId).HasMaxLength(50);
            entity.Property(e => e.CompanyKey).HasMaxLength(50);
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);

            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CompanyKey);
            entity.HasIndex(e => e.CorrelationId);
        });
    }
}
