namespace Visanion.Modules.Catalog.Domain.VisaTypes;

using Visanion.Modules.Catalog.Domain.VisaTypeTranslations;

public sealed class VisaType
{
    private readonly List<VisaTypeTranslation> _names = [];
    private List<RequiredDocumentKind> _requiredDocumentKinds = [];

    public Guid Id { get; set; }
    public Guid CountryId { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public IReadOnlyCollection<VisaTypeTranslation> Names => _names;
    public IReadOnlyCollection<RequiredDocumentKind> RequiredDocumentKinds => _requiredDocumentKinds;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static VisaType Create(
        Guid countryId,
        string code,
        IReadOnlyDictionary<string, string> names,
        IEnumerable<RequiredDocumentKind> requiredDocumentKinds,
        DateTime utcNow)
    {
        var visaType = new VisaType
        {
            Id = Guid.NewGuid(),
            CountryId = countryId,
            Code = code,
            CreatedOnUtc = utcNow
        };

        visaType.Rename(names, utcNow);
        visaType.RequireDocuments(requiredDocumentKinds, utcNow);

        return visaType;
    }

    public void Rename(IReadOnlyDictionary<string, string> names, DateTime utcNow)
    {
        _names.RemoveAll(translation => !names.ContainsKey(translation.Locale));

        foreach (var (locale, name) in names)
        {
            var translation = _names.Find(existing => existing.Locale == locale);
            if (translation is null)
            {
                _names.Add(VisaTypeTranslation.Create(Id, locale, name));
            }
            else
            {
                translation.Rename(name);
            }
        }

        UpdatedOnUtc = utcNow;
    }

    public void RequireDocuments(IEnumerable<RequiredDocumentKind> kinds, DateTime utcNow)
    {
        _requiredDocumentKinds = [.. kinds.Distinct()];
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
