namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaType;

public sealed record VisaTypeDetailsResponse(
    Guid Id,
    Guid CountryId,
    string Code,
    bool IsActive,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
