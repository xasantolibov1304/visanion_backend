namespace Visanion.Modules.Users.Application.Sessions.RefreshSession;

using FluentValidation;
using Visanion.Modules.Users.Application.Accounts;

internal sealed class RefreshSessionCommandValidator : AbstractValidator<RefreshSessionCommand>
{
    public RefreshSessionCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().MaximumLength(AccountLimits.RefreshTokenMaxLength);
    }
}
