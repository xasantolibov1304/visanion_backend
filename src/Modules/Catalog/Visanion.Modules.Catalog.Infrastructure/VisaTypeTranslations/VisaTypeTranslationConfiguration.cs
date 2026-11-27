namespace Visanion.Modules.Catalog.Infrastructure.VisaTypeTranslations;

using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Visanion.Common.Application.Localization;
using Visanion.Modules.Catalog.Application.VisaTypes;
using Visanion.Modules.Catalog.Domain.VisaTypeTranslations;

internal sealed class VisaTypeTranslationConfiguration : IEntityTypeConfiguration<VisaTypeTranslation>
{
    public void Configure(EntityTypeBuilder<VisaTypeTranslation> builder)
    {
        builder.ToTable("visa_type_translations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Locale).HasMaxLength(TranslationLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(VisaTypeLimits.NameMaxLength).IsRequired();

        builder.HasIndex(x => new { x.VisaTypeId, x.Locale }).IsUnique();
    }
}
