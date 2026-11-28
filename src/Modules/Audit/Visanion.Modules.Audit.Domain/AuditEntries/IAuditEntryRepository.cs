namespace Visanion.Modules.Audit.Domain.AuditEntries;

public interface IAuditEntryRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(AuditEntry entry);
}
