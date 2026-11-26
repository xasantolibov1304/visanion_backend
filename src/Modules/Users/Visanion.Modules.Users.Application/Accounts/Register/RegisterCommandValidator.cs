namespace Visanion.Modules.Users.Application.Accounts.Register;

using FluentValidation;

internal sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(AccountLimits.EmailMaxLength);
        RuleFor(x => x.Password).NotEmpty().Length(AccountLimits.PasswordMinLength, AccountLimits.PasswordMaxLength);
    }
}
