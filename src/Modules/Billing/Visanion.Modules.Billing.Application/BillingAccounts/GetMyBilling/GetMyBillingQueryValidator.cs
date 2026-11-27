namespace Visanion.Modules.Billing.Application.BillingAccounts.GetMyBilling;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetMyBillingQueryValidator : AbstractValidator<GetMyBillingQuery>
{
    public GetMyBillingQueryValidator()
    {
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
