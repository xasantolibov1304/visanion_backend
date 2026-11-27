namespace Visanion.Modules.Documents.Domain.DocumentFindings;

public sealed class DocumentFinding
{
    public Guid Id { get; set; }
    public Guid DocumentCheckId { get; set; }
    public int Number { get; set; }
    public FindingSeverity Severity { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;

    public static DocumentFinding Create(int number, FindingSeverity severity, string title, string detail) =>
        new()
        {
            Id = Guid.NewGuid(),
            Number = number,
            Severity = severity,
            Title = title,
            Detail = detail
        };
}
