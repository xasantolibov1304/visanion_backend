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

    public static readonly Error AlreadyPending = Error.Conflict(
        "Feedback.AlreadyPending",
        en: "Feedback for this interview is being written. Wait until it is ready.",
        uz: "Bu intervyu uchun fikr-mulohaza yozilmoqda. Tayyor bo'lishini kuting.",
        ru: "Отзыв для этого интервью уже составляется. Дождитесь, пока он будет готов.");

    public static readonly Error InterviewNotFinished = Error.Conflict(
        "Feedback.InterviewNotFinished",
        en: "Feedback can be written only for a finished interview.",
        uz: "Fikr-mulohaza faqat tugagan intervyu uchun yoziladi.",
        ru: "Отзыв можно составить только для завершённого интервью.");

    public static readonly Error NoAnswers = Error.Conflict(
        "Feedback.NoAnswers",
        en: "No question was answered in this interview, so there is nothing to give feedback on.",
        uz: "Bu intervyuda birorta savolga javob berilmagan, baholanadigan narsa yo'q.",
        ru: "В этом интервью нет ни одного ответа, оценивать нечего.");

    public static readonly Error NotReady = Error.Conflict(
        "Feedback.NotReady",
        en: "Your feedback is not ready yet. You can talk it through with the consul once it is written.",
        uz: "Fikr-mulohazangiz hali tayyor emas. U yozilgach, uni konsul bilan muhokama qilishingiz mumkin.",
        ru: "Ваш отзыв ещё не готов. Обсудить его с консулом можно, когда он будет составлен.");

    public static readonly Error DiscussionUnavailable = Error.NotFound(
        "Feedback.DiscussionUnavailable",
        en: "Talking through feedback is not available for this visa yet.",
        uz: "Bu viza uchun fikr-mulohazani muhokama qilish hali mavjud emas.",
        ru: "Обсуждение отзыва для этой визы пока недоступно.");

    public static readonly Error DiscussionEnded = Error.Failure(
        "Feedback.DiscussionEnded",
        en: "The voice connection ended. Reconnect to keep talking about your feedback.",
        uz: "Ovozli ulanish uzildi. Fikr-mulohaza haqida suhbatni davom ettirish uchun qayta ulaning.",
        ru: "Голосовое соединение прервалось. Подключитесь снова, чтобы продолжить обсуждение отзыва.");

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
