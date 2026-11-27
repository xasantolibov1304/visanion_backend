namespace Visanion.Modules.Billing.Application.Allowances.GetDocumentAllowance;

using FluentValidation;

internal sealed class GetDocumentAllowanceQueryValidator : AbstractValidator<GetDocumentAllowanceQuery>
{
    public GetDocumentAllowanceQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
