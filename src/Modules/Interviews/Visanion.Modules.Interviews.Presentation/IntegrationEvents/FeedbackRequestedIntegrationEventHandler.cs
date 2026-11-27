namespace Visanion.Modules.Interviews.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.FeedbackReports.GenerateFeedback;
using Visanion.Modules.Interviews.IntegrationEvents;

internal sealed class FeedbackRequestedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<FeedbackRequestedIntegrationEvent>
{
    public override async Task<Result> HandleAsync(
        FeedbackRequestedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(new GenerateFeedbackCommand(integrationEvent.InterviewId), cancellationToken);
}
