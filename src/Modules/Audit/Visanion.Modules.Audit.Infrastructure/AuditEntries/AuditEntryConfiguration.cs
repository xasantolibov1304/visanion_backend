namespace Visanion.Modules.Audit.Infrastructure.AuditEntries;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Audit.Application.AuditEntries;
using Visanion.Modules.Audit.Domain.AuditEntries;

internal sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("audit_entries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.SourceModule).HasMaxLength(AuditEntryLimits.SourceModuleMaxLength).IsRequired();
        builder.Property(x => x.Resource).HasMaxLength(AuditEntryLimits.ResourceMaxLength).IsRequired();
        builder.Property(x => x.OccurredOnUtc).IsRequired();
        builder.Property(x => x.RecordedOnUtc).IsRequired();

        builder.HasIndex(x => x.OccurredOnUtc);
        builder.HasIndex(x => new { x.UserId, x.OccurredOnUtc });
        builder.HasIndex(x => new { x.AdminId, x.OccurredOnUtc });
    }
}
