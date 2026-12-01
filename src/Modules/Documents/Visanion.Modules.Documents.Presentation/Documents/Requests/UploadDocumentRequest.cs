namespace Visanion.Modules.Documents.Presentation.Documents.Requests;

internal sealed record UploadDocumentRequest
{
    public string? CountryCode { get; init; }
    public string? VisaTypeCode { get; init; }
    public string? Kind { get; init; }
}
