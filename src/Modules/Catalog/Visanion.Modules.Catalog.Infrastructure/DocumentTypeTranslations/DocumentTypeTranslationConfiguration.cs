namespace Visanion.Modules.Catalog.Infrastructure.DocumentTypeTranslations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Common.Application.Localization;
using Visanion.Modules.Catalog.Application.DocumentTypes;
using Visanion.Modules.Catalog.Domain.DocumentTypeTranslations;

internal sealed class DocumentTypeTranslationConfiguration : IEntityTypeConfiguration<DocumentTypeTranslation>
{
    public void Configure(EntityTypeBuilder<DocumentTypeTranslation> builder)
    {
        builder.ToTable("document_type_translations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Locale).HasMaxLength(TranslationLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(DocumentTypeLimits.NameMaxLength).IsRequired();

        builder.HasIndex(x => new { x.DocumentTypeId, x.Locale }).IsUnique();
    }
}
