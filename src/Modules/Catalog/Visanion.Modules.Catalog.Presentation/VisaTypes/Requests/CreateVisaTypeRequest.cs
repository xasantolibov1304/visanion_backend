namespace Visanion.Modules.Catalog.Presentation.VisaTypes.Requests;

using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed record CreateVisaTypeRequest
{
    public Guid CountryId { get; init; }
    public string Code { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
    public IReadOnlyCollection<RequiredDocumentKind>? RequiredDocumentKinds { get; init; }
}
