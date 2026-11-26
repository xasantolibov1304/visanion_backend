namespace Visanion.Modules.Catalog.Application.Questions.GetQuestion;

public sealed record QuestionDetailsResponse(
    Guid Id,
    Guid VisaTypeId,
    int SortOrder,
    bool IsActive,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();
}
