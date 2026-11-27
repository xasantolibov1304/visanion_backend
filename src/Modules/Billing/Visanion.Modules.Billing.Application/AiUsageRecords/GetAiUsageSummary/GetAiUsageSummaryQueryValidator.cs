namespace Visanion.Modules.Billing.Application.AiUsageRecords.GetAiUsageSummary;

using FluentValidation;

internal sealed class GetAiUsageSummaryQueryValidator : AbstractValidator<GetAiUsageSummaryQuery>
{
    public GetAiUsageSummaryQueryValidator()
    {
        RuleFor(x => x.To).GreaterThanOrEqualTo(x => x.From);
        RuleFor(x => x)
            .Must(x => x.To.DayNumber - x.From.DayNumber < AiUsageLimits.MaxSummaryDays)
            .WithName("To");
    }
}
