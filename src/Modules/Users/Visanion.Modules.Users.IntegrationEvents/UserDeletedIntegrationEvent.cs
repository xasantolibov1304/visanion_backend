namespace Visanion.Modules.Users.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record UserDeletedIntegrationEvent(Guid Id, DateTime OccurredOnUtc, Guid UserId)
    : IntegrationEvent(Id, OccurredOnUtc);
