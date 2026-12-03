namespace Visanion.Modules.Billing.Infrastructure.UsageLimits;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Billing.Domain.UsageLimits;

internal sealed class UsageLimitConfiguration : IEntityTypeConfiguration<UsageLimit>
{
    private const int DefaultTrialInterviews = 1;
    private const int DefaultTrialDocumentUploads = 1;
    private const int DefaultTrialDocumentChecks = 1;
    private const int DefaultDocumentUploadsPerDay = 10;
    private const int DefaultDocumentChecksPerDay = 3;
    private const int DefaultTrialFeedbackDiscussionsPerInterview = 1;
    private const int DefaultTrialFeedbackDiscussionMinutes = 5;

    private static readonly DateTime SeededOnUtc = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<UsageLimit> builder)
    {
        builder.ToTable("usage_limits");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasData(new UsageLimit
        {
            Id = UsageLimit.CurrentId,
            TrialInterviews = DefaultTrialInterviews,
            TrialDocumentUploads = DefaultTrialDocumentUploads,
            TrialDocumentChecks = DefaultTrialDocumentChecks,
            DocumentUploadsPerDay = DefaultDocumentUploadsPerDay,
            DocumentChecksPerDay = DefaultDocumentChecksPerDay,
            TrialFeedbackDiscussionsPerInterview = DefaultTrialFeedbackDiscussionsPerInterview,
            TrialFeedbackDiscussionMinutes = DefaultTrialFeedbackDiscussionMinutes,
            UpdatedOnUtc = SeededOnUtc
        });
    }
}
