namespace Visanion.Modules.Users.Application.UserConsents.WithdrawMyConsent;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.UserConsents;
using Visanion.Modules.Users.Domain.Users;

public sealed record WithdrawMyConsentCommand(ConsentType Type) : ICommand;

internal sealed class WithdrawMyConsentCommandHandler(
    IUnitOfWork unitOfWork,
    IUserRepository repository,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<WithdrawMyConsentCommand>
{
    public async Task<Result> Handle(WithdrawMyConsentCommand request, CancellationToken cancellationToken)
    {
        var user = await repository.GetAsync(currentUser.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        user.WithdrawConsent(request.Type, dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
