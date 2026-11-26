namespace Visanion.Modules.Catalog.Domain.Questions;

using Visanion.Common.Domain;

public static class QuestionErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Question.NotFound",
        en: "The question was not found.",
        uz: "Savol topilmadi.",
        ru: "Вопрос не найден.");
}
