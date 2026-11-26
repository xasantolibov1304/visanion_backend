namespace Visanion.Modules.Users.Application.Sessions.Login;

using FluentValidation;
using Visanion.Modules.Users.Application.Accounts;

internal sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().MaximumLength(AccountLimits.EmailMaxLength);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(AccountLimits.PasswordMaxLength);
    }
}
