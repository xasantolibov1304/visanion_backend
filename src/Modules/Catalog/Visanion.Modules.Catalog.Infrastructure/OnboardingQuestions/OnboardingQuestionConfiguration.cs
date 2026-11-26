namespace Visanion.Modules.Catalog.Infrastructure.OnboardingQuestions;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Application.OnboardingQuestions;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed class OnboardingQuestionConfiguration : IEntityTypeConfiguration<OnboardingQuestion>
{
    public void Configure(EntityTypeBuilder<OnboardingQuestion> builder)
    {
        builder.ToTable("onboarding_questions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Key).HasMaxLength(OnboardingQuestionLimits.KeyMaxLength).IsRequired();
        builder.Property(x => x.AnswerType).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasOne<VisaType>()
            .WithMany()
            .HasForeignKey(x => x.VisaTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Texts)
            .WithOne()
            .HasForeignKey(x => x.OnboardingQuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Texts).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.VisaTypeId, x.Key }).IsUnique();
    }
}
