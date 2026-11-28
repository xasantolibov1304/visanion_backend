namespace Visanion.Modules.Documents.Infrastructure.Auditing;

using Visanion.Common.Application.Clock;
using Visanion.Modules.Documents.Application.Abstractions.Auditing;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.IntegrationEvents;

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
