namespace Visanion.Modules.Interviews.Application.Interviews;

using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

internal static class InterviewIntegrationEvents
{
    internal const string ConsulTurnPurpose = "InterviewConsul";

    internal static InterviewFinishedIntegrationEvent Finished(Interview interview, DateTime utcNow) =>
        new(
            Guid.NewGuid(),
            utcNow,
            interview.Id,
            interview.UserId,
            interview.CountryCode,
            interview.VisaTypeCode,
            interview.Interviewer.ToString());

    internal static AiUsageRecordedIntegrationEvent ConsulTurnUsage(Interview interview, ModelUsage usage, DateTime utcNow) =>
        new(
            Guid.NewGuid(),
            utcNow,
            interview.UserId,
            interview.Id,
            ConsulTurnPurpose,
            usage.ModelId,
            usage.InputTokens,
            usage.OutputTokens,
            usage.CacheReadTokens,
            usage.CacheWriteTokens);
}
