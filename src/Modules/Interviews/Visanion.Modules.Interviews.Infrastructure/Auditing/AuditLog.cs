namespace Visanion.Modules.Interviews.Infrastructure.Auditing;

using Visanion.Common.Application.Clock;
using Visanion.Modules.Interviews.Application.Abstractions.Auditing;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.IntegrationEvents;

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
