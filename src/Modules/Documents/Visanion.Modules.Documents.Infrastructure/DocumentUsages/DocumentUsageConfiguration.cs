namespace Visanion.Modules.Documents.Infrastructure.DocumentUsages;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Documents.Domain.DocumentUsages;

internal sealed class DocumentUsageConfiguration : IEntityTypeConfiguration<DocumentUsage>
{
    public void Configure(EntityTypeBuilder<DocumentUsage> builder)
    {
        builder.ToTable("document_usages");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.UserId).ValueGeneratedNever();
        builder.Property(x => x.UploadsUsed).IsRequired().IsConcurrencyToken();
        builder.Property(x => x.ChecksUsed).IsRequired().IsConcurrencyToken();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();
    }
}
