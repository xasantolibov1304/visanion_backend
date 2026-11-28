namespace Visanion.Modules.Users.Application.Users.SetUserRole;

using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.Domain.Users;

public sealed record SetUserRoleCommand(Guid UserId, string Role) : ICommand;

internal sealed class SetUserRoleCommandHandler(
    IUnitOfWork unitOfWork,
    IUserRepository repository,
    IIdentityProvider identityProvider,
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
            return await identityProvider.AccountExistsAsync(request.UserId, cancellationToken)
                ? Result.Failure(UserErrors.ProfileRequired)
                : Result.Failure(AccountErrors.NotFound);
        }

        user.SetRoles(StoredRoles(request.Role));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static string[] StoredRoles(string role) => role == Roles.User ? [] : [role];
}
