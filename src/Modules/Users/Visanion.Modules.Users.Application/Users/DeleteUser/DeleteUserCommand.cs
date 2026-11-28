namespace Visanion.Modules.Users.Application.Users.DeleteUser;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Events;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.IntegrationEvents;

public sealed record DeleteUserCommand(Guid UserId) : ICommand;

internal sealed class DeleteUserCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider,
    ICurrentUser currentUser,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<DeleteUserCommand>
{
    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId == currentUser.UserId)
        {
            return Result.Failure(AccountErrors.CannotDeleteOwnAccount);
        }

        if (!await identityProvider.RemoveAccountAsync(request.UserId, cancellationToken))
        {
            return Result.Failure(AccountErrors.NotFound);
        }

        eventOutbox.Add(new UserDeletedIntegrationEvent(Guid.NewGuid(), dateTimeProvider.UtcNow, request.UserId));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
