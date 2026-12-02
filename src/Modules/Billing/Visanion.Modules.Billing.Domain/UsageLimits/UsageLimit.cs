namespace Visanion.Modules.Billing.Domain.UsageLimits;

public sealed class UsageLimit
{
    public static readonly Guid CurrentId = new("6f1c2a4e-9b3d-4c57-8e21-0a5d7b9c3e14");

    public Guid Id { get; set; }
    public int TrialInterviews { get; set; }
    public int TrialDocumentUploads { get; set; }
    public int TrialDocumentChecks { get; set; }
    public int DocumentUploadsPerDay { get; set; }
    public int DocumentChecksPerDay { get; set; }
    public int TrialFeedbackDiscussionsPerInterview { get; set; }
    public int TrialFeedbackDiscussionMinutes { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public void Change(
        int trialInterviews,
        int trialDocumentUploads,
        int trialDocumentChecks,
        int documentUploadsPerDay,
        int documentChecksPerDay,
        int trialFeedbackDiscussionsPerInterview,
        int trialFeedbackDiscussionMinutes,
        DateTime utcNow)
    {
        TrialInterviews = trialInterviews;
        TrialDocumentUploads = trialDocumentUploads;
        TrialDocumentChecks = trialDocumentChecks;
        DocumentUploadsPerDay = documentUploadsPerDay;
        DocumentChecksPerDay = documentChecksPerDay;
        TrialFeedbackDiscussionsPerInterview = trialFeedbackDiscussionsPerInterview;
        TrialFeedbackDiscussionMinutes = trialFeedbackDiscussionMinutes;
        UpdatedOnUtc = utcNow;
    }
}
