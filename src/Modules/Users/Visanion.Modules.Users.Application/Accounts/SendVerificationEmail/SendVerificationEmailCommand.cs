namespace Visanion.Modules.Users.Application.Accounts.SendVerificationEmail;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;

public sealed record SendVerificationEmailCommand : ICommand;

internal sealed class SendVerificationEmailCommandHandler(
    IIdentityProviderClient identityProvider,
    IAccountRepository accounts,
    ICurrentUser currentUser) : ICommandHandler<SendVerificationEmailCommand>
{
    public async Task<Result> Handle(SendVerificationEmailCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetAsync(currentUser.UserId, cancellationToken);
        if (account is null)
        {
            return Result.Failure(AccountErrors.NotFound);
        }

        if (account.EmailVerified)
        {
            return Result.Failure(AccountErrors.EmailAlreadyVerified);
        }

        return await identityProvider.SendVerificationEmailAsync(account.Id, cancellationToken);
    }
}
