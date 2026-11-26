namespace Visanion.Modules.Catalog.Application.Questions.GetQuestions;

public sealed record QuestionFilter(Guid? VisaTypeId = null, bool? IsActive = null)
{
    public static readonly QuestionFilter None = new();
}
