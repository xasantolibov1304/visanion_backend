namespace Visanion.Modules.Interviews.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record InterviewFinishedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid InterviewId,
    Guid UserId,
    string CountryCode,
    string VisaTypeCode,
    string Interviewer,
    int AnsweredTurns)
    : IntegrationEvent(Id, OccurredOnUtc);
