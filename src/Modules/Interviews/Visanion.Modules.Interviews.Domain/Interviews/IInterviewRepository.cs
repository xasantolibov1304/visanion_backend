namespace Visanion.Modules.Interviews.Domain.Interviews;

public interface IInterviewRepository
{
    Task<Interview?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> HasInProgressAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Interview?> GetLatestFinishedAsync(Guid userId, CancellationToken cancellationToken = default);

    void Insert(Interview interview);

    Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
