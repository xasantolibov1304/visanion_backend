namespace Visanion.Modules.Catalog.Presentation.VisaTypes.Requests;

internal sealed record CreateVisaTypeRequest
{
    public Guid CountryId { get; init; }
    public string Code { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
    public IReadOnlyCollection<string>? RequiredDocumentTypes { get; init; }
}
