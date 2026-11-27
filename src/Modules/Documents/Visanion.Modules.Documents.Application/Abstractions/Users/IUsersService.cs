namespace Visanion.Modules.Documents.Application.Abstractions.Users;

public interface IUsersService
{
    Task<bool> HasAiProcessingConsentAsync(Guid userId, CancellationToken cancellationToken = default);
}
