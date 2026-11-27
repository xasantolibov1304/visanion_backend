namespace Visanion.Modules.Billing.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.InterviewCharges.ConsumeInterviewCredit;
using Visanion.Modules.Interviews.IntegrationEvents;

internal sealed class InterviewFinishedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<InterviewFinishedIntegrationEvent>
{
    public override async Task<Result> HandleAsync(
        InterviewFinishedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(
            new ConsumeInterviewCreditCommand(
                integrationEvent.InterviewId,
                integrationEvent.UserId,
                integrationEvent.AnsweredTurns),
            cancellationToken);
}
