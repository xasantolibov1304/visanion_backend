namespace Visanion.Modules.Billing.Infrastructure.AiUsageRecords;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Billing.Application.AiUsageRecords;
using Visanion.Modules.Billing.Domain.AiUsageRecords;

internal sealed class AiUsageRecordConfiguration : IEntityTypeConfiguration<AiUsageRecord>
{
    public void Configure(EntityTypeBuilder<AiUsageRecord> builder)
    {
        builder.ToTable("ai_usage_records");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.SourceModule).HasMaxLength(AiUsageLimits.SourceModuleMaxLength).IsRequired();
        builder.Property(x => x.Purpose).HasMaxLength(AiUsageLimits.PurposeMaxLength).IsRequired();
        builder.Property(x => x.ModelId).HasMaxLength(AiUsageLimits.ModelIdMaxLength).IsRequired();
        builder.Property(x => x.OccurredOnUtc).IsRequired();

        builder.HasIndex(x => x.OccurredOnUtc);
        builder.HasIndex(x => new { x.UserId, x.OccurredOnUtc });
    }
}
