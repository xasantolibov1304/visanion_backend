namespace Visanion.Modules.Users.Application.Accounts.ForgotPassword;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record ForgotPasswordCommand(string Email) : ICommand;

internal sealed class ForgotPasswordCommandHandler(IIdentityProviderClient identityProvider)
    : ICommandHandler<ForgotPasswordCommand>
{
    public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        await identityProvider.SendPasswordResetEmailAsync(AccountEmails.Normalize(request.Email), cancellationToken);

        return Result.Success();
    }
}
