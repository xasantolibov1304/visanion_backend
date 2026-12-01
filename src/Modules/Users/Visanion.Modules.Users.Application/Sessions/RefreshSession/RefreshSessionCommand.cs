namespace Visanion.Modules.Users.Application.Sessions.RefreshSession;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.Users;

public sealed record RefreshSessionCommand(string RefreshToken) : ICommand<TokenResponse>;

internal sealed class RefreshSessionCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityProviderClient identityProvider,
    IAccountRepository accounts,
    IUserRepository users,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RefreshSessionCommand, TokenResponse>
{
    public async Task<Result<TokenResponse>> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
    {
        var refreshed = await identityProvider.RefreshAsync(request.RefreshToken, cancellationToken);
        if (refreshed.IsFailure)
        {
            return Result.Failure<TokenResponse>(refreshed.Error);
        }

        await AccountSynchronization.ApplyAsync(accounts, users, refreshed.Data, dateTimeProvider.UtcNow, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TokenResponse.From(refreshed.Data);
    }
}
