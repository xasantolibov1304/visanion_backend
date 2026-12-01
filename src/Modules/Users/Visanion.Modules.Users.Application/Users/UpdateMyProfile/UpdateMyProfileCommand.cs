namespace Visanion.Modules.Users.Application.Users.UpdateMyProfile;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Users;

public sealed record UpdateMyProfileCommand(
    string FirstName,
    string LastName,
    string CountryCode,
    string PreferredLocale,
    string TimeZone) : ICommand, IUserProfileInput;

internal sealed class UpdateMyProfileCommandHandler(
    IUnitOfWork unitOfWork,
    IUserRepository repository,
    IIdentityProviderClient identityProvider,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateMyProfileCommand>
{
    public async Task<Result> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await repository.GetAsync(currentUser.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        user.UpdateProfile(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            request.CountryCode,
            request.PreferredLocale,
            request.TimeZone,
            dateTimeProvider.UtcNow);

        var synchronized = await identityProvider.UpdateProfileAsync(user.Id, IdentityProfile.Of(user), cancellationToken);
        if (synchronized.IsFailure)
        {
            return synchronized;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
