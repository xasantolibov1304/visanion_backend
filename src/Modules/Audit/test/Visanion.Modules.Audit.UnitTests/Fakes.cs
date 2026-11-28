namespace Visanion.Modules.Audit.UnitTests;

using Visanion.Modules.Audit.Application.Abstractions.Data;
using Visanion.Modules.Audit.Domain.AuditEntries;

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(0);
    }
}

internal sealed class FakeAuditEntryRepository : IAuditEntryRepository
{
    private readonly List<AuditEntry> _entries = [];

    public IReadOnlyCollection<AuditEntry> Entries => _entries;

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_entries.Exists(entry => entry.Id == id));

    public void Insert(AuditEntry entry) => _entries.Add(entry);
}
