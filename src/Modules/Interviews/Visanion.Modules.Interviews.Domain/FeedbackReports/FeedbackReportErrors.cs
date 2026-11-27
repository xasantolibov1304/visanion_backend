namespace Visanion.Modules.Interviews.Domain.FeedbackReports;

using Visanion.Common.Domain;

public static class FeedbackReportErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Feedback.NotFound",
        en: "There is no feedback for this interview. Feedback is written once you have answered at least one question.",
        uz: "Bu intervyu uchun fikr-mulohaza yo'q. U kamida bitta savolga javob berganingizdan keyin yoziladi.",
        ru: "Для этого интервью нет отзыва. Он появляется, если вы ответили хотя бы на один вопрос.");

    public static readonly Error NotPending = Error.Conflict(
        "Feedback.NotPending",
        en: "This feedback has already been written.",
        uz: "Bu fikr-mulohaza allaqachon yozilgan.",
        ru: "Этот отзыв уже составлен.");

    public static readonly Error NotFailed = Error.Conflict(
        "Feedback.NotFailed",
        en: "This feedback is ready or still being written, so there is nothing to retry.",
        uz: "Bu fikr-mulohaza tayyor yoki hali yozilmoqda, qayta urinishga hojat yo'q.",
        ru: "Этот отзыв уже готов или ещё составляется, повторять нечего.");

    public static readonly Error ModelUnavailable = Error.Failure(
        "Feedback.ModelUnavailable",
        en: "The AI could not write your feedback right now.",
        uz: "AI hozir fikr-mulohazangizni yoza olmadi.",
        ru: "ИИ сейчас не смог составить ваш отзыв.");

    public static readonly Error ModelOutputInvalid = Error.Failure(
        "Feedback.ModelOutputInvalid",
        en: "The AI wrote feedback that could not be used.",
        uz: "AI yaroqsiz fikr-mulohaza yozdi.",
        ru: "ИИ составил отзыв, который нельзя использовать.");

    public static readonly Error PromptUnavailable = Error.Failure(
        "Feedback.PromptUnavailable",
        en: "Feedback for this visa is not available yet.",
        uz: "Bu viza uchun fikr-mulohaza hali mavjud emas.",
        ru: "Отзывы для этой визы пока недоступны.");
}
