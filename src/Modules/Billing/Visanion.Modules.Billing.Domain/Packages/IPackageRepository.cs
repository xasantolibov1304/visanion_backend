namespace Visanion.Modules.Billing.Domain.Packages;

public interface IPackageRepository
{
    Task<Package?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default);

    void Insert(Package package);
}
