namespace Visanion.Modules.Catalog.Infrastructure.OnboardingQuestionTranslations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Application.OnboardingQuestions;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.OnboardingQuestionTranslations;

internal sealed class OnboardingQuestionTranslationConfiguration : IEntityTypeConfiguration<OnboardingQuestionTranslation>
{
    public void Configure(EntityTypeBuilder<OnboardingQuestionTranslation> builder)
    {
        builder.ToTable("onboarding_question_translations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Locale).HasMaxLength(TranslationLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.Text).HasMaxLength(OnboardingQuestionLimits.TextMaxLength).IsRequired();

        builder.HasIndex(x => new { x.OnboardingQuestionId, x.Locale }).IsUnique();
    }
}
