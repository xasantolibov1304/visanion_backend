namespace Visanion.Modules.Users.Infrastructure.Auditing;

using Visanion.Common.Application.Clock;
using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Events;
using Visanion.Modules.Users.IntegrationEvents;

internal sealed class AuditLog(
    IEventOutbox eventOutbox,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : IAuditLog
{
    public void RecordView(Guid userId, string resource, Guid resourceId) =>
        eventOutbox.Add(new PrivateDataViewedIntegrationEvent(
            Guid.NewGuid(),
            dateTimeProvider.UtcNow,
            currentUser.UserId,
            userId,
            resource,
            resourceId));
}
