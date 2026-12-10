namespace Visanion.Modules.Users.Application.Users.DeleteMyAccount;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Events;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.IntegrationEvents;

public sealed record DeleteMyAccountCommand : ICommand;

internal sealed class DeleteMyAccountCommandHandler(
    IUnitOfWork unitOfWork,
    IAccountRepository accounts,
    IIdentityProviderClient identityProvider,
    ICurrentUser currentUser,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<DeleteMyAccountCommand>
{
    public async Task<Result> Handle(DeleteMyAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var deleted = await identityProvider.DeleteAccountAsync(userId, cancellationToken);
        if (deleted.IsFailure)
        {
            return deleted;
        }

        var account = await accounts.GetAsync(userId, cancellationToken);
        if (account is not null)
        {
            accounts.Remove(account);
        }

        eventOutbox.Add(new UserDeletedIntegrationEvent(Guid.NewGuid(), dateTimeProvider.UtcNow, userId));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
