namespace Visanion.Modules.Users.Application.Sessions.RefreshSession;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.Sessions;
using Visanion.Modules.Users.Domain.Users;

public sealed record RefreshSessionCommand(string RefreshToken) : ICommand<TokenResponse>;

internal sealed class RefreshSessionCommandHandler(
    IUnitOfWork unitOfWork,
    ISessionRepository sessions,
    IUserRepository users,
    IRefreshTokenGenerator refreshTokens,
    IAccessTokenIssuer accessTokenIssuer,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RefreshSessionCommand, TokenResponse>
{
    public async Task<Result<TokenResponse>> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
    {
        var presentedHash = refreshTokens.HashOf(request.RefreshToken);

        var session = await sessions.GetByRefreshTokenHashAsync(presentedHash, cancellationToken);
        if (session is null)
        {
            return Result.Failure<TokenResponse>(SessionErrors.Invalid);
        }

        var utcNow = dateTimeProvider.UtcNow;
        var nextToken = refreshTokens.Generate();

        var refreshed = session.Refresh(presentedHash, nextToken.Hash, utcNow, refreshTokens.Lifetime);

        var profile = refreshed.IsSuccess ? await users.GetAsync(session.UserId, cancellationToken) : null;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return refreshed.IsSuccess
            ? SessionTokens.Create(accessTokenIssuer, session, profile, nextToken.Value, utcNow)
            : Result.Failure<TokenResponse>(refreshed.Error);
    }
}
