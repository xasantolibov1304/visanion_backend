namespace Visanion.Modules.Interviews.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Interviews.DeleteInterviewsDataForUser;
using Visanion.Modules.Users.IntegrationEvents;

internal sealed class UserDeletedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<UserDeletedIntegrationEvent>
{
    public override async Task<Result> HandleAsync(
        UserDeletedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(new DeleteInterviewsDataForUserCommand(integrationEvent.UserId), cancellationToken);
}
