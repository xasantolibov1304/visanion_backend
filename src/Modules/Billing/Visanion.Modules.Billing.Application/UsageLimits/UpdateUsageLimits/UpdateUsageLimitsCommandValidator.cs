namespace Visanion.Modules.Billing.Application.UsageLimits.UpdateUsageLimits;

using FluentValidation;

internal sealed class UpdateUsageLimitsCommandValidator : AbstractValidator<UpdateUsageLimitsCommand>
{
    public UpdateUsageLimitsCommandValidator()
    {
        RuleFor(x => x.TrialInterviews).InclusiveBetween(0, UsageLimitBounds.MaxTrial);
        RuleFor(x => x.TrialDocumentUploads).InclusiveBetween(0, UsageLimitBounds.MaxTrial);
        RuleFor(x => x.TrialDocumentChecks).InclusiveBetween(0, UsageLimitBounds.MaxTrial);
        RuleFor(x => x.DocumentUploadsPerDay).InclusiveBetween(0, UsageLimitBounds.MaxPerDay);
        RuleFor(x => x.DocumentChecksPerDay).InclusiveBetween(0, UsageLimitBounds.MaxPerDay);
        RuleFor(x => x.TrialFeedbackDiscussionsPerInterview)
            .InclusiveBetween(0, UsageLimitBounds.MaxFeedbackDiscussionsPerInterview);
        RuleFor(x => x.TrialFeedbackDiscussionMinutes)
            .InclusiveBetween(0, UsageLimitBounds.MaxFeedbackDiscussionMinutes);
        RuleFor(x => x.TrialFeedbackDiscussionMinutes)
            .GreaterThan(0)
            .When(x => x.TrialFeedbackDiscussionsPerInterview > 0);
    }
}
