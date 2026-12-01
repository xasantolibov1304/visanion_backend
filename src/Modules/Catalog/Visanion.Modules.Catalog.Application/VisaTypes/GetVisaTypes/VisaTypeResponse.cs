namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;

public sealed record VisaTypeResponse(Guid Id, string Code, string Name)
{
    public IReadOnlyList<RequiredDocumentResponse> RequiredDocuments { get; init; } = [];
}
