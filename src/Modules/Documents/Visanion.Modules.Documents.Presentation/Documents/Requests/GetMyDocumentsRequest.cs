namespace Visanion.Modules.Documents.Presentation.Documents.Requests;

internal sealed record GetMyDocumentsRequest
{
    public string? CountryCode { get; init; }
    public string? VisaTypeCode { get; init; }
}
