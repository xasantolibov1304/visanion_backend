namespace Visanion.Modules.Catalog.Application.VisaTypes.GetAllVisaTypes;

public sealed record VisaTypeSummaryResponse(
    Guid Id,
    Guid CountryId,
    string CountryCode,
    string Code,
    string Name,
    bool IsActive,
    DateTime UpdatedOnUtc);
