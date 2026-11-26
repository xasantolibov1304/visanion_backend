namespace Visanion.Modules.Users.Application.Sessions.Logout;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.Sessions;

public sealed record LogoutCommand(string RefreshToken) : ICommand;

internal sealed class LogoutCommandHandler(
    IUnitOfWork unitOfWork,
    ISessionRepository sessions,
    IRefreshTokenGenerator refreshTokens,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<LogoutCommand>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByRefreshTokenHashAsync(refreshTokens.HashOf(request.RefreshToken), cancellationToken);
        if (session is null)
        {
            return Result.Success();
        }

        session.Revoke(dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
