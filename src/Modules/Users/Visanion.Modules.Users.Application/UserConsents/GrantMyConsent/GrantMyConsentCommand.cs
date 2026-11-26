namespace Visanion.Modules.Users.Application.UserConsents.GrantMyConsent;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.UserConsents;
using Visanion.Modules.Users.Domain.Users;

public sealed record GrantMyConsentCommand(ConsentType Type, string Version) : ICommand;

internal sealed class GrantMyConsentCommandHandler(
    IUnitOfWork unitOfWork,
    IUserRepository repository,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<GrantMyConsentCommand>
{
    public async Task<Result> Handle(GrantMyConsentCommand request, CancellationToken cancellationToken)
    {
        var user = await repository.GetAsync(currentUser.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        user.GrantConsent(request.Type, request.Version.Trim(), dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
