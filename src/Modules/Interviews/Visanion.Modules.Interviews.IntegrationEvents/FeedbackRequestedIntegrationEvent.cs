namespace Visanion.Modules.Interviews.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record FeedbackRequestedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid InterviewId,
    Guid UserId)
    : IntegrationEvent(Id, OccurredOnUtc);
