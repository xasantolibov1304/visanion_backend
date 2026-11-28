namespace Visanion.Modules.Catalog.Presentation.VisaTypes.Requests;

using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed record UpdateVisaTypeRequest
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
    public bool IsActive { get; init; }
    public IReadOnlyCollection<RequiredDocumentKind>? RequiredDocumentKinds { get; init; }
}
