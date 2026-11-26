namespace Visanion.Modules.Catalog.Presentation.Countries.Requests;

internal sealed record UpdateCountryRequest
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
    public bool IsActive { get; init; }
}
