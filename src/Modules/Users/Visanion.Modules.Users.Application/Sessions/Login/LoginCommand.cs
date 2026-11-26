namespace Visanion.Modules.Users.Application.Sessions.Login;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Sessions;
using Visanion.Modules.Users.Domain.Users;

public sealed record LoginCommand(string Email, string Password) : ICommand<TokenResponse>;

internal sealed class LoginCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider,
    ISessionRepository sessions,
    IUserRepository users,
    IRefreshTokenGenerator refreshTokens,
    IAccessTokenIssuer accessTokenIssuer,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<LoginCommand, TokenResponse>
{
    public async Task<Result<TokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var verified = await identityProvider.VerifyPasswordAsync(request.Email.Trim(), request.Password, cancellationToken);
        if (verified.IsFailure)
        {
            return Result.Failure<TokenResponse>(verified.Error);
        }

        var utcNow = dateTimeProvider.UtcNow;
        var refreshToken = refreshTokens.Generate();

        var session = Session.Start(verified.Data, refreshToken.Hash, utcNow, refreshTokens.Lifetime);
        sessions.Insert(session);

        var profile = await users.GetAsync(session.UserId, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return SessionTokens.Create(accessTokenIssuer, session, profile, refreshToken.Value, utcNow);
    }
}
