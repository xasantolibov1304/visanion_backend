namespace Visanion.Modules.Documents.Infrastructure.ExtractedFields;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Domain.ExtractedFields;

internal sealed class ExtractedFieldConfiguration : IEntityTypeConfiguration<ExtractedField>
{
    public void Configure(EntityTypeBuilder<ExtractedField> builder)
    {
        builder.ToTable("extracted_fields");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Field).IsRequired();
        builder.Property(x => x.Value).HasMaxLength(DocumentLimits.FieldValueMaxLength).IsRequired();

        builder.HasIndex(x => new { x.DocumentId, x.Field }).IsUnique();
    }
}
