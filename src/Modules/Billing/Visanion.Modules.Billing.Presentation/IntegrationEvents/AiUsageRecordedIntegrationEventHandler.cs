namespace Visanion.Modules.Billing.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.AiUsageRecords.RecordAiUsage;
using Visanion.Modules.Interviews.IntegrationEvents;

internal sealed class AiUsageRecordedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<AiUsageRecordedIntegrationEvent>
{
    private const string SourceModule = "Interviews";

    public override async Task<Result> HandleAsync(
        AiUsageRecordedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(
            new RecordAiUsageCommand
            {
                UsageId = integrationEvent.Id,
                UserId = integrationEvent.UserId,
                SourceModule = SourceModule,
                SourceId = integrationEvent.InterviewId,
                Purpose = integrationEvent.Purpose,
                ModelId = integrationEvent.ModelId,
                InputTokens = integrationEvent.InputTokens,
                OutputTokens = integrationEvent.OutputTokens,
                CacheReadTokens = integrationEvent.CacheReadTokens,
                CacheWriteTokens = integrationEvent.CacheWriteTokens,
                OccurredOnUtc = integrationEvent.OccurredOnUtc
            },
            cancellationToken);
}
