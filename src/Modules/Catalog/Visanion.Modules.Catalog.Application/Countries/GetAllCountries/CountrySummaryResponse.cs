namespace Visanion.Modules.Catalog.Application.Countries.GetAllCountries;

public sealed record CountrySummaryResponse(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    DateTime UpdatedOnUtc);
