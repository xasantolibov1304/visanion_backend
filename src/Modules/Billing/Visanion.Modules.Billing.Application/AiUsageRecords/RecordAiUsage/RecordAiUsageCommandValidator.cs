namespace Visanion.Modules.Billing.Application.AiUsageRecords.RecordAiUsage;

using FluentValidation;

internal sealed class RecordAiUsageCommandValidator : AbstractValidator<RecordAiUsageCommand>
{
    public RecordAiUsageCommandValidator()
    {
        RuleFor(x => x.UsageId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.SourceId).NotEmpty();
        RuleFor(x => x.SourceModule).NotEmpty().MaximumLength(AiUsageLimits.SourceModuleMaxLength);
        RuleFor(x => x.Purpose).NotEmpty().MaximumLength(AiUsageLimits.PurposeMaxLength);
        RuleFor(x => x.ModelId).NotEmpty().MaximumLength(AiUsageLimits.ModelIdMaxLength);
        RuleFor(x => x.InputTokens).GreaterThanOrEqualTo(0);
        RuleFor(x => x.OutputTokens).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CacheReadTokens).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CacheWriteTokens).GreaterThanOrEqualTo(0);
    }
}
