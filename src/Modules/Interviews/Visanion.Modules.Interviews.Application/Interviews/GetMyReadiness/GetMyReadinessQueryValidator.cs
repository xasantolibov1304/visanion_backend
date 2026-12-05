namespace Visanion.Modules.Interviews.Application.Interviews.GetMyReadiness;

using FluentValidation;

internal sealed class GetMyReadinessQueryValidator : AbstractValidator<GetMyReadinessQuery>
{
    public GetMyReadinessQueryValidator()
    {
        RuleFor(x => x.VisaTypeCode).MaximumLength(InterviewLimits.VisaTypeCodeMaxLength);
    }
}
