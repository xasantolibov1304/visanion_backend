namespace Visanion.Modules.Billing.Application.Allowances.GetInterviewAllowance;

using FluentValidation;

internal sealed class GetInterviewAllowanceQueryValidator : AbstractValidator<GetInterviewAllowanceQuery>
{
    public GetInterviewAllowanceQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
