namespace Visanion.Modules.Interviews.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record AiUsageRecordedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid UserId,
    Guid InterviewId,
    string Purpose,
    string ModelId,
    int InputTokens,
    int OutputTokens,
    int CacheReadTokens,
    int CacheWriteTokens)
    : IntegrationEvent(Id, OccurredOnUtc);
