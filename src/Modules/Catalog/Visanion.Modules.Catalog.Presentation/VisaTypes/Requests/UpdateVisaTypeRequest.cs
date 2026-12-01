namespace Visanion.Modules.Catalog.Presentation.VisaTypes.Requests;

internal sealed record UpdateVisaTypeRequest
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
    public bool IsActive { get; init; }
    public IReadOnlyCollection<string>? RequiredDocumentTypes { get; init; }
}
