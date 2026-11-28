namespace Visanion.Modules.Billing.Domain.AiUsageRecords;

public interface IAiUsageRecordRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(AiUsageRecord record);

    Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
