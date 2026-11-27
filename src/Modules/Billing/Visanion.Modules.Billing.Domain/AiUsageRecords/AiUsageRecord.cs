namespace Visanion.Modules.Billing.Domain.AiUsageRecords;

public sealed class AiUsageRecord
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string SourceModule { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int CacheReadTokens { get; set; }
    public int CacheWriteTokens { get; set; }
    public long CostMicroUsd { get; set; }
    public DateTime OccurredOnUtc { get; set; }

    public static AiUsageRecord Create(
        Guid id,
        Guid userId,
        string sourceModule,
        Guid sourceId,
        string purpose,
        DateTime occurredOnUtc) =>
        new()
        {
            Id = id,
            UserId = userId,
            SourceModule = sourceModule,
            SourceId = sourceId,
            Purpose = purpose,
            OccurredOnUtc = occurredOnUtc
        };

    public void CountTokens(
        string modelId,
        int inputTokens,
        int outputTokens,
        int cacheReadTokens,
        int cacheWriteTokens,
        long costMicroUsd)
    {
        ModelId = modelId;
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        CacheReadTokens = cacheReadTokens;
        CacheWriteTokens = cacheWriteTokens;
        CostMicroUsd = costMicroUsd;
    }
}
