namespace Visanion.Modules.Billing.Application.BillingAccounts.GetUserBilling;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetUserBillingQueryValidator : AbstractValidator<GetUserBillingQuery>
{
    public GetUserBillingQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
