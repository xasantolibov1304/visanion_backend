namespace Visanion.Modules.Billing.Application.UsageLimits;

public sealed record UsageLimitsResponse(
    int TrialInterviews,
    int TrialDocumentUploads,
    int TrialDocumentChecks,
    int DocumentUploadsPerDay,
    int DocumentChecksPerDay,
    int TrialFeedbackDiscussionsPerInterview,
    int TrialFeedbackDiscussionMinutes,
    DateTime UpdatedOnUtc);
