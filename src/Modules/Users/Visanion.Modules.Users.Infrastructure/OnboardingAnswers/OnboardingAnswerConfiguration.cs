namespace Visanion.Modules.Users.Infrastructure.OnboardingAnswers;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Users.Application.Onboardings;
using Visanion.Modules.Users.Domain.OnboardingAnswers;

internal sealed class OnboardingAnswerConfiguration : IEntityTypeConfiguration<OnboardingAnswer>
{
    public void Configure(EntityTypeBuilder<OnboardingAnswer> builder)
    {
        builder.ToTable("onboarding_answers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.QuestionKey).HasMaxLength(OnboardingLimits.QuestionKeyMaxLength).IsRequired();
        builder.Property(x => x.Value).HasMaxLength(OnboardingLimits.AnswerMaxLength).IsRequired();

        builder.HasIndex(x => new { x.OnboardingId, x.QuestionKey }).IsUnique();
    }
}
