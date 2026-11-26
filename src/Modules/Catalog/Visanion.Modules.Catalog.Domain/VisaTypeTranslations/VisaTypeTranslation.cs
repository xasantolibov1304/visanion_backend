namespace Visanion.Modules.Catalog.Domain.VisaTypeTranslations;

public sealed class VisaTypeTranslation
{
    public Guid Id { get; set; }
    public Guid VisaTypeId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public static VisaTypeTranslation Create(Guid visaTypeId, string locale, string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            VisaTypeId = visaTypeId,
            Locale = locale,
            Name = name
        };

    public void Rename(string name) => Name = name;
}
