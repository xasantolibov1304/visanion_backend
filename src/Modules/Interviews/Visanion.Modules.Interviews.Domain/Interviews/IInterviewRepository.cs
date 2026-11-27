namespace Visanion.Modules.Interviews.Domain.Interviews;

public interface IInterviewRepository
{
    Task<Interview?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(Interview interview);
}
