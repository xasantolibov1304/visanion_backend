namespace Visanion.Modules.Users.Application.UserConsents.WithdrawMyConsent;

using FluentValidation;

internal sealed class WithdrawMyConsentCommandValidator : AbstractValidator<WithdrawMyConsentCommand>
{
    public WithdrawMyConsentCommandValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
    }
}
