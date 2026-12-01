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
    }
}
