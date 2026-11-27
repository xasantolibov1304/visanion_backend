namespace Visanion.Modules.Documents.Users;

using MediatR;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Users.Application.Users.GetApplicantProfile;

public sealed class UsersService(ISender sender) : IUsersService
{
    public async Task<bool> HasAiProcessingConsentAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var profile = await sender.Send(new GetApplicantProfileQuery(userId), cancellationToken);

        return profile.IsSuccess && profile.Data.HasAiProcessingConsent;
    }
}
