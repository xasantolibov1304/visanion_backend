namespace Visanion.Modules.Interviews.Infrastructure.FeedbackCriteria;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;

internal sealed class FeedbackCriterionConfiguration : IEntityTypeConfiguration<FeedbackCriterion>
{
    public void Configure(EntityTypeBuilder<FeedbackCriterion> builder)
    {
        builder.ToTable("feedback_criteria");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Criterion).IsRequired();
        builder.Property(x => x.Score).IsRequired();
        builder.Property(x => x.Comment).IsRequired();

        builder.HasIndex(x => new { x.FeedbackReportId, x.Criterion }).IsUnique();
    }
}
