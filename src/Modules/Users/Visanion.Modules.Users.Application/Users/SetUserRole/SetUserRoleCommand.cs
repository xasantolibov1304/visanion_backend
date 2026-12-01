namespace Visanion.Modules.Users.Application.Users.SetUserRole;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.Users;

public sealed record SetUserRoleCommand(Guid UserId, string Role) : ICommand;

internal sealed class SetUserRoleCommandHandler(
    IUnitOfWork unitOfWork,
    IUserRepository repository,
    IAccountRepository accounts,
    IIdentityProviderClient identityProvider,
    ICurrentUser currentUser) : ICommandHandler<SetUserRoleCommand>
{
    public async Task<Result> Handle(SetUserRoleCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == currentUser.UserId)
        {
            return Result.Failure(UserErrors.CannotChangeOwnRole);
        }

        var user = await repository.GetAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return await accounts.GetAsync(request.UserId, cancellationToken) is not null
                ? Result.Failure(UserErrors.ProfileRequired)
                : Result.Failure(AccountErrors.NotFound);
        }

        string[] roles = ApplicationRoles.Stored([request.Role]);

        var assigned = await identityProvider.SetRolesAsync(user.Id, roles, cancellationToken);
        if (assigned.IsFailure)
        {
            return assigned;
        }

        await identityProvider.SignOutEverywhereAsync(user.Id, cancellationToken);

        user.SetRoles(roles);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
