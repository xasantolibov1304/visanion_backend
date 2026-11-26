namespace Visanion.Modules.Catalog.Application.Countries.GetCountry;

public sealed record CountryDetailsResponse(
    Guid Id,
    string Code,
    bool IsActive,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
