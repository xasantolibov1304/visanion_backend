namespace Visanion.Modules.Catalog.Domain.DocumentTypes;

using Visanion.Modules.Catalog.Domain.DocumentTypeTranslations;

public sealed class DocumentType
{
    private readonly List<DocumentTypeTranslation> _names = [];

    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DocumentCategory Category { get; set; }
    public int SortOrder { get; set; }
    public bool AllowsMultipleFiles { get; set; }
    public IReadOnlyCollection<DocumentTypeTranslation> Names => _names;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static DocumentType Create(
        string code,
        DocumentCategory category,
        int sortOrder,
        bool allowsMultipleFiles,
        IReadOnlyDictionary<string, string> names,
        DateTime utcNow)
    {
        var documentType = new DocumentType
        {
            Id = Guid.NewGuid(),
            Code = code,
            CreatedOnUtc = utcNow
        };

        documentType.Change(category, sortOrder, allowsMultipleFiles, names, utcNow);

        return documentType;
    }

    public void Change(
        DocumentCategory category,
        int sortOrder,
        bool allowsMultipleFiles,
        IReadOnlyDictionary<string, string> names,
        DateTime utcNow)
    {
        Category = category;
        SortOrder = sortOrder;
        AllowsMultipleFiles = allowsMultipleFiles;

        _names.RemoveAll(translation => !names.ContainsKey(translation.Locale));

        foreach (var (locale, name) in names)
        {
            var translation = _names.Find(existing => existing.Locale == locale);
            if (translation is null)
            {
                _names.Add(DocumentTypeTranslation.Create(Id, locale, name));
            }
            else
            {
                translation.Rename(name);
            }
        }

        UpdatedOnUtc = utcNow;
    }
}
