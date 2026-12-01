namespace Visanion.Modules.Users.Application.Accounts.ForgotPassword;

using FluentValidation;

internal sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(AccountLimits.EmailMaxLength);
    }
}
