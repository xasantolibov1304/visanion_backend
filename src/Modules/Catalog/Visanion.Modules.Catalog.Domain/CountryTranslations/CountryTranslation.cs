namespace Visanion.Modules.Catalog.Domain.CountryTranslations;

public sealed class CountryTranslation
{
    public Guid Id { get; set; }
    public Guid CountryId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public static CountryTranslation Create(Guid countryId, string locale, string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            CountryId = countryId,
            Locale = locale,
            Name = name
        };

    public void Rename(string name) => Name = name;
}
