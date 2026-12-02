namespace Visanion.Modules.Interviews.Infrastructure.Interviews;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.ToTable("interviews");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CountryCode).HasMaxLength(InterviewLimits.CountryCodeLength).IsFixedLength().IsRequired();
        builder.Property(x => x.VisaTypeCode).HasMaxLength(InterviewLimits.VisaTypeCodeMaxLength).IsRequired();
        builder.Property(x => x.Language).HasMaxLength(InterviewLimits.LanguageMaxLength).IsRequired();
        builder.Property(x => x.FeedbackLanguage).HasMaxLength(InterviewLimits.LanguageMaxLength).IsRequired();
        builder.Property(x => x.Mode).IsRequired();
        builder.Property(x => x.Difficulty).IsRequired();
        builder.Property(x => x.Interviewer).IsRequired();
        builder.Property(x => x.MinTurns).IsRequired();
        builder.Property(x => x.MaxTurns).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.TerminatedFor);
        builder.Property(x => x.FeedbackDiscussionsStarted).IsRequired().IsConcurrencyToken();
        builder.Property(x => x.StartedOnUtc).IsRequired();

        builder.HasMany(x => x.Turns)
            .WithOne()
            .HasForeignKey(x => x.InterviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Turns).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Ignore(x => x.AnsweredTurns);

        builder.HasIndex(x => new { x.UserId, x.StartedOnUtc });
    }
}
