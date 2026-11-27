namespace Visanion.Modules.Billing.Application.AiUsageRecords.GetAiUsageSummary;

public sealed record AiUsageSummaryResponse(
    DateOnly Day,
    string Purpose,
    string ModelId,
    int Calls,
    long InputTokens,
    long OutputTokens,
    long CacheReadTokens,
    long CacheWriteTokens,
    long CostMicroUsd);
