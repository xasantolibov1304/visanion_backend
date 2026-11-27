namespace Visanion.Modules.Billing.Users;

using MediatR;
using Visanion.Modules.Billing.Application.Abstractions.Users;
using Visanion.Modules.Users.Application.Users.GetApplicantProfile;

public sealed class UsersService(ISender sender) : IUsersService
{
    public async Task<bool> UserExistsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var profile = await sender.Send(new GetApplicantProfileQuery(userId), cancellationToken);

        return profile.IsSuccess;
    }
}
