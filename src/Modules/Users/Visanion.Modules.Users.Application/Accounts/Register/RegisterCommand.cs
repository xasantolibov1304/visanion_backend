namespace Visanion.Modules.Users.Application.Accounts.Register;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record RegisterCommand(string Email, string Password) : ICommand<Guid>;

internal sealed class RegisterCommandHandler(IIdentityProvider identityProvider) : ICommandHandler<RegisterCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken) =>
        await identityProvider.RegisterAsync(request.Email.Trim(), request.Password, cancellationToken);
}
