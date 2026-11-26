namespace Visanion.Modules.Catalog.Infrastructure.CountryTranslations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Application.Countries;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.CountryTranslations;

internal sealed class CountryTranslationConfiguration : IEntityTypeConfiguration<CountryTranslation>
{
    public void Configure(EntityTypeBuilder<CountryTranslation> builder)
    {
        builder.ToTable("country_translations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Locale).HasMaxLength(TranslationLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(CountryLimits.NameMaxLength).IsRequired();

        builder.HasIndex(x => new { x.CountryId, x.Locale }).IsUnique();
    }
}
