namespace Visanion.Modules.Documents.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record DocumentCheckRequestedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid DocumentCheckId,
    Guid UserId)
    : IntegrationEvent(Id, OccurredOnUtc);
