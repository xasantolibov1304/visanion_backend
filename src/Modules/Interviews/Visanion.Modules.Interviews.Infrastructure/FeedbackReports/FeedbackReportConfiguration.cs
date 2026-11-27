namespace Visanion.Modules.Interviews.Infrastructure.FeedbackReports;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed class FeedbackReportConfiguration : IEntityTypeConfiguration<FeedbackReport>
{
    public void Configure(EntityTypeBuilder<FeedbackReport> builder)
    {
        builder.ToTable("feedback_reports");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Language).HasMaxLength(InterviewLimits.LanguageMaxLength).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.FailureCode).HasMaxLength(InterviewLimits.FailureCodeMaxLength);
        builder.Property(x => x.RequestedOnUtc).IsRequired();

        builder.HasOne<Interview>()
            .WithMany()
            .HasForeignKey(x => x.InterviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Criteria)
            .WithOne()
            .HasForeignKey(x => x.FeedbackReportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.AnswerReviews)
            .WithOne()
            .HasForeignKey(x => x.FeedbackReportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Criteria).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.AnswerReviews).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.InterviewId, x.RequestedOnUtc });
        builder.HasIndex(x => x.InterviewId)
            .IsUnique()
            .HasFilter($"status = {(int)FeedbackStatus.Pending}");
        builder.HasIndex(x => x.UserId);
    }
}
