namespace Visanion.Modules.Catalog.Domain.Countries;

using Visanion.Modules.Catalog.Domain.CountryTranslations;

public sealed class Country
{
    private readonly List<CountryTranslation> _names = [];

    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public IReadOnlyCollection<CountryTranslation> Names => _names;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static Country Create(string code, IReadOnlyDictionary<string, string> names, DateTime utcNow)
    {
        var country = new Country
        {
            Id = Guid.NewGuid(),
            Code = code,
            CreatedOnUtc = utcNow
        };

        country.Rename(names, utcNow);

        return country;
    }

    public void Rename(IReadOnlyDictionary<string, string> names, DateTime utcNow)
    {
        _names.RemoveAll(translation => !names.ContainsKey(translation.Locale));

        foreach (var (locale, name) in names)
        {
            var translation = _names.Find(existing => existing.Locale == locale);
            if (translation is null)
            {
                _names.Add(CountryTranslation.Create(Id, locale, name));
            }
            else
            {
                translation.Rename(name);
            }
        }

        UpdatedOnUtc = utcNow;
    }

    public void Activate(DateTime utcNow)
    {
        IsActive = true;
        UpdatedOnUtc = utcNow;
    }

    public void Deactivate(DateTime utcNow)
    {
        IsActive = false;
        UpdatedOnUtc = utcNow;
    }
}
