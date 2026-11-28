namespace Visanion.Modules.Audit.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Audit.Application.Abstractions.Data;
using Visanion.Modules.Audit.Domain.AuditEntries;
using Visanion.Modules.Audit.Infrastructure.AuditEntries;

public sealed class AuditDbContext(DbContextOptions<AuditDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<AuditEntry> AuditEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Audit);

        modelBuilder.ApplyConfiguration(new AuditEntryConfiguration());
    }
}
