namespace Visanion.Modules.Documents.Presentation.DocumentChecks.Requests;

internal sealed record RequestDocumentCheckRequest
{
    public string CountryCode { get; init; } = string.Empty;
    public string VisaTypeCode { get; init; } = string.Empty;
    public string Language { get; init; } = string.Empty;
}
