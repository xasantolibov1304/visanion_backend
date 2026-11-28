namespace Visanion.Modules.Audit.Infrastructure.AuditEntries;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Audit.Domain.AuditEntries;
using Visanion.Modules.Audit.Infrastructure.Database;

internal sealed class AuditEntryRepository(AuditDbContext dbContext) : IAuditEntryRepository
{
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.AuditEntries.AnyAsync(x => x.Id == id, cancellationToken);

    public void Insert(AuditEntry entry) => dbContext.AuditEntries.Add(entry);
}
