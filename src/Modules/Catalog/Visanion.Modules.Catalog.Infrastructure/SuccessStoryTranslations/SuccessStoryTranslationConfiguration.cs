namespace Visanion.Modules.Catalog.Infrastructure.SuccessStoryTranslations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Common.Application.Localization;
using Visanion.Modules.Catalog.Application.SuccessStories;
using Visanion.Modules.Catalog.Domain.SuccessStoryTranslations;

internal sealed class SuccessStoryTranslationConfiguration : IEntityTypeConfiguration<SuccessStoryTranslation>
{
    public void Configure(EntityTypeBuilder<SuccessStoryTranslation> builder)
    {
        builder.ToTable("success_story_translations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Locale).HasMaxLength(TranslationLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.City).HasMaxLength(SuccessStoryLimits.CityMaxLength).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(SuccessStoryLimits.TitleMaxLength).IsRequired();
        builder.Property(x => x.Body).HasMaxLength(SuccessStoryLimits.BodyMaxLength).IsRequired();

        builder.HasIndex(x => new { x.SuccessStoryId, x.Locale }).IsUnique();
    }
}
