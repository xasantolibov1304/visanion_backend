namespace Visanion.Modules.Interviews.Infrastructure.AnswerReviews;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Interviews.Domain.AnswerReviews;

internal sealed class AnswerReviewConfiguration : IEntityTypeConfiguration<AnswerReview>
{
    public void Configure(EntityTypeBuilder<AnswerReview> builder)
    {
        builder.ToTable("answer_reviews");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TurnNumber).IsRequired();
        builder.Property(x => x.Assessment).IsRequired();
        builder.Property(x => x.IsFlagged).IsRequired();

        builder.HasIndex(x => new { x.FeedbackReportId, x.TurnNumber }).IsUnique();
    }
}
