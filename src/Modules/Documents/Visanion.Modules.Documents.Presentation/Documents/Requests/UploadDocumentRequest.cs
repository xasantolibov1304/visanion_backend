namespace Visanion.Modules.Documents.Presentation.Documents.Requests;

using Visanion.Modules.Documents.Domain.Documents;

internal sealed record UploadDocumentRequest
{
    public string? CountryCode { get; init; }
    public string? VisaTypeCode { get; init; }
    public DocumentKind? Kind { get; init; }
}
