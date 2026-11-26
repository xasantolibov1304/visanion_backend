namespace Visanion.Modules.Catalog.Infrastructure.QuestionTranslations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Application.Questions;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.QuestionTranslations;

internal sealed class QuestionTranslationConfiguration : IEntityTypeConfiguration<QuestionTranslation>
{
    public void Configure(EntityTypeBuilder<QuestionTranslation> builder)
    {
        builder.ToTable("question_translations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Locale).HasMaxLength(TranslationLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.Text).HasMaxLength(QuestionLimits.TextMaxLength).IsRequired();

        builder.HasIndex(x => new { x.QuestionId, x.Locale }).IsUnique();
    }
}
