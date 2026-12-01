namespace Visanion.Modules.Documents.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;
using Visanion.Modules.Documents.Infrastructure.DocumentChecks;
using Visanion.Modules.Documents.Infrastructure.DocumentFindings;
using Visanion.Modules.Documents.Infrastructure.Documents;
using Visanion.Modules.Documents.Infrastructure.DocumentUsages;
using Visanion.Modules.Documents.Infrastructure.ExtractedFields;

public sealed class DocumentsDbContext(DbContextOptions<DocumentsDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Document> Documents { get; set; }

    internal DbSet<DocumentCheck> DocumentChecks { get; set; }

    internal DbSet<DocumentUsage> DocumentUsages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Documents);

        modelBuilder.ApplyConfiguration(new DocumentConfiguration());
        modelBuilder.ApplyConfiguration(new ExtractedFieldConfiguration());
        modelBuilder.ApplyConfiguration(new DocumentCheckConfiguration());
        modelBuilder.ApplyConfiguration(new DocumentFindingConfiguration());
        modelBuilder.ApplyConfiguration(new DocumentUsageConfiguration());
        modelBuilder.ApplyOutbox();
    }
}
