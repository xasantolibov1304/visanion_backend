namespace Visanion.Modules.Users.Application.Sessions.Login;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.Users;

public sealed record LoginCommand(string Email, string Password) : ICommand<TokenResponse>;

internal sealed class LoginCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityProviderClient identityProvider,
    IAccountRepository accounts,
    IUserRepository users,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<LoginCommand, TokenResponse>
{
    public async Task<Result<TokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var signedIn = await identityProvider.SignInAsync(request.Email.Trim(), request.Password, cancellationToken);
        if (signedIn.IsFailure)
        {
            return Result.Failure<TokenResponse>(signedIn.Error);
        }

        await AccountSynchronization.ApplyAsync(accounts, users, signedIn.Data, dateTimeProvider.UtcNow, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TokenResponse.From(signedIn.Data);
    }
}
