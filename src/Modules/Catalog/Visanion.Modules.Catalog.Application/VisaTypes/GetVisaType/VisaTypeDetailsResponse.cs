namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaType;

using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record VisaTypeDetailsResponse(
    Guid Id,
    Guid CountryId,
    string Code,
    bool IsActive,
    IReadOnlyList<RequiredDocumentKind> RequiredDocumentKinds,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
