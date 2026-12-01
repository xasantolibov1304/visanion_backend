namespace Visanion.Modules.Billing.Presentation.UsageLimits.Requests;

internal sealed record UpdateUsageLimitsRequest
{
    public int TrialInterviews { get; init; }
    public int TrialDocumentUploads { get; init; }
    public int TrialDocumentChecks { get; init; }
    public int DocumentUploadsPerDay { get; init; }
    public int DocumentChecksPerDay { get; init; }
}
