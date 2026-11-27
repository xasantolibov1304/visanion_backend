namespace Visanion.Modules.Documents.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record DocumentUploadedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid DocumentId,
    Guid UserId,
    string CountryCode,
    string VisaTypeCode,
    string Kind)
    : IntegrationEvent(Id, OccurredOnUtc);
