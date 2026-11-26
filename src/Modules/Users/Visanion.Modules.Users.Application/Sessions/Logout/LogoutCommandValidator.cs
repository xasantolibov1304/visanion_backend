namespace Visanion.Modules.Users.Application.Sessions.Logout;

using FluentValidation;
using Visanion.Modules.Users.Application.Accounts;

internal sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().MaximumLength(AccountLimits.RefreshTokenMaxLength);
    }
}
