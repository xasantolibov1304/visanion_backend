namespace Visanion.Modules.Documents.Application.Documents.GetMyDocuments;

using Visanion.Modules.Documents.Domain.Documents;

public sealed record DocumentSummaryResponse(
    Guid Id,
    string CountryCode,
    string VisaTypeCode,
    DocumentKind Kind,
    string FileName,
    string ContentType,
    long SizeBytes,
    DocumentStatus Status,
    bool? KindMatches,
    string? FailureCode,
    bool HasFile,
    DateTime UploadedOnUtc,
    DateTime? AnalyzedOnUtc,
    DateTime FileExpiresOnUtc);
