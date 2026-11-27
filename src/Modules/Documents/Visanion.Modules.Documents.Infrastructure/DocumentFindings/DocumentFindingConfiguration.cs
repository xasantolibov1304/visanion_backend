namespace Visanion.Modules.Documents.Infrastructure.DocumentFindings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Domain.DocumentFindings;

internal sealed class DocumentFindingConfiguration : IEntityTypeConfiguration<DocumentFinding>
{
    public void Configure(EntityTypeBuilder<DocumentFinding> builder)
    {
        builder.ToTable("document_findings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Number).IsRequired();
        builder.Property(x => x.Severity).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(DocumentLimits.FindingTitleMaxLength).IsRequired();
        builder.Property(x => x.Detail).HasMaxLength(DocumentLimits.FindingDetailMaxLength).IsRequired();

        builder.HasIndex(x => new { x.DocumentCheckId, x.Number }).IsUnique();
    }
}
