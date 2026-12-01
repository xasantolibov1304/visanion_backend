namespace Visanion.Modules.Documents.Application.Documents.GetMyDocumentAllowance;

public sealed record MyDocumentAllowanceResponse(
    bool HasAiProcessingConsent,
    bool HasPaidPlan,
    int UploadsLeftToday,
    int ChecksLeftToday,
    int FreeUploadsLeft,
    int FreeChecksLeft);
