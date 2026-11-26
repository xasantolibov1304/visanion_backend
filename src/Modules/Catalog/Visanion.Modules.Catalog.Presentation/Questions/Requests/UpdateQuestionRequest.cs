namespace Visanion.Modules.Catalog.Presentation.Questions.Requests;

internal sealed record UpdateQuestionRequest
{
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();
}
