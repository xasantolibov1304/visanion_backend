namespace Visanion.Modules.Users.Application.Users.CreateMyProfile;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Users;

public sealed record CreateMyProfileCommand(
    string FirstName,
    string LastName,
    string CountryCode,
    string PreferredLocale,
    string TimeZone) : ICommand<Guid>, IUserProfileInput;

internal sealed class CreateMyProfileCommandHandler(
    IUnitOfWork unitOfWork,
    IUserRepository repository,
    IIdentityProviderClient identityProvider,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateMyProfileCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateMyProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        if (await repository.ExistsAsync(userId, cancellationToken))
        {
            return Result.Failure<Guid>(UserErrors.AlreadyRegistered);
        }

        var user = User.Create(
            userId,
            request.FirstName.Trim(),
            request.LastName.Trim(),
            request.CountryCode,
            request.PreferredLocale,
            request.TimeZone,
            dateTimeProvider.UtcNow);

        var synchronized = await identityProvider.UpdateProfileAsync(userId, IdentityProfile.Of(user), cancellationToken);
        if (synchronized.IsFailure)
        {
            return Result.Failure<Guid>(synchronized.Error);
        }

        repository.Insert(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(user.Id);
    }
}
