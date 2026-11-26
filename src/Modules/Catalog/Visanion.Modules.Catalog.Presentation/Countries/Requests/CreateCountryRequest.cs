namespace Visanion.Modules.Catalog.Presentation.Countries.Requests;

internal sealed record CreateCountryRequest
{
    public string Code { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
