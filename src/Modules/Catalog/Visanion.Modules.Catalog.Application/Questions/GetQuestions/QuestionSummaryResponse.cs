namespace Visanion.Modules.Catalog.Application.Questions.GetQuestions;

public sealed record QuestionSummaryResponse(
    Guid Id,
    Guid VisaTypeId,
    string Text,
    int SortOrder,
    bool IsActive,
    DateTime UpdatedOnUtc);
