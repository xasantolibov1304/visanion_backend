namespace Visanion.Modules.Interviews.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record PrivateDataViewedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid AdminId,
    Guid UserId,
    string Resource,
    Guid ResourceId)
    : IntegrationEvent(Id, OccurredOnUtc);
