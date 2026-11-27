namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

using Visanion.Modules.Documents.Domain.DocumentChecks;

public sealed record DocumentCheckSummaryResponse(
    Guid Id,
    string CountryCode,
    string VisaTypeCode,
    string Language,
    DocumentCheckStatus Status,
    RiskLevel? RiskLevel,
    string? FailureCode,
    int DocumentCount,
    DateTime RequestedOnUtc,
    DateTime? CompletedOnUtc);
