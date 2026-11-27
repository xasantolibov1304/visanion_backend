namespace Visanion.Modules.Documents.Presentation.DocumentChecks.Requests;

internal sealed record GetMyDocumentChecksRequest
{
    public string? CountryCode { get; init; }
    public string? VisaTypeCode { get; init; }
}
