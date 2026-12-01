namespace Visanion.Modules.Users.Application.Sessions.Logout;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record LogoutCommand(string RefreshToken) : ICommand;

internal sealed class LogoutCommandHandler(IIdentityProviderClient identityProvider) : ICommandHandler<LogoutCommand>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken) =>
        await identityProvider.SignOutAsync(request.RefreshToken, cancellationToken);
}
