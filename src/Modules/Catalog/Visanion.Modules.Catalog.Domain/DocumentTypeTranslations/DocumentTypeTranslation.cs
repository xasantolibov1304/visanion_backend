namespace Visanion.Modules.Catalog.Domain.DocumentTypeTranslations;

public sealed class DocumentTypeTranslation
{
    public Guid Id { get; set; }
    public Guid DocumentTypeId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public static DocumentTypeTranslation Create(Guid documentTypeId, string locale, string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            DocumentTypeId = documentTypeId,
            Locale = locale,
            Name = name
        };

    public void Rename(string name) => Name = name;
}
