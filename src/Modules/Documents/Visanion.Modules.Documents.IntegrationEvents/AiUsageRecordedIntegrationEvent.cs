namespace Visanion.Modules.Documents.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record AiUsageRecordedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid UserId,
    Guid SourceId,
    string Purpose,
    string ModelId,
    int InputTokens,
    int OutputTokens,
    int CacheReadTokens,
    int CacheWriteTokens)
    : IntegrationEvent(Id, OccurredOnUtc);
