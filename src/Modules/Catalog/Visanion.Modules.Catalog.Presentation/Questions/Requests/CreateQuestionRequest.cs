namespace Visanion.Modules.Catalog.Presentation.Questions.Requests;

internal sealed record CreateQuestionRequest
{
    public Guid VisaTypeId { get; init; }
    public int SortOrder { get; init; }
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();
}
