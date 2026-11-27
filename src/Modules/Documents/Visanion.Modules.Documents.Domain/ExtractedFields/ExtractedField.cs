namespace Visanion.Modules.Documents.Domain.ExtractedFields;

public sealed class ExtractedField
{
    public const int KeptNumberCharacters = 4;

    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public DocumentField Field { get; set; }
    public string Value { get; set; } = string.Empty;

    public static ExtractedField Create(DocumentField field, string value) =>
        new()
        {
            Id = Guid.NewGuid(),
            Field = field,
            Value = field == DocumentField.DocumentNumber ? LastCharacters(value) : value
        };

    private static string LastCharacters(string number)
    {
        var compact = string.Concat(number.Where(char.IsLetterOrDigit));

        return compact.Length <= KeptNumberCharacters ? compact : compact[^KeptNumberCharacters..];
    }
}
