namespace Visanion.Common.Infrastructure.Outbox;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    internal const string TableName = "outbox_messages";

    private const int TypeMaxLength = 512;
    private const int ErrorMaxLength = 512;

    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable(TableName);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Type).HasMaxLength(TypeMaxLength).IsRequired();
        builder.Property(x => x.Content).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.OccurredOnUtc).IsRequired();
        builder.Property(x => x.ProcessedOnUtc);
        builder.Property(x => x.AttemptCount).IsRequired();
        builder.Property(x => x.Error).HasMaxLength(ErrorMaxLength);

        builder.HasIndex(x => x.OccurredOnUtc).HasFilter("processed_on_utc IS NULL");
    }
}
