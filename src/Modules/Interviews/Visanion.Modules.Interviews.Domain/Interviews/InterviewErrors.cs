namespace Visanion.Modules.Interviews.Domain.Interviews;

using Visanion.Common.Domain;

public static class InterviewErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Interview.NotFound",
        en: "The interview was not found.",
        uz: "Intervyu topilmadi.",
        ru: "Интервью не найдено.");

    public static readonly Error TurnNotFound = Error.NotFound(
        "Interview.TurnNotFound",
        en: "This question was not found in the interview.",
        uz: "Bu savol intervyuda topilmadi.",
        ru: "Этот вопрос не найден в интервью.");

    public static readonly Error AlreadyFinished = Error.Conflict(
        "Interview.AlreadyFinished",
        en: "This interview has already ended. Start a new one to keep practising.",
        uz: "Bu intervyu allaqachon tugagan. Mashqni davom ettirish uchun yangisini boshlang.",
        ru: "Это интервью уже завершено. Начните новое, чтобы продолжить практику.");

    public static readonly Error QuestionPending = Error.Conflict(
        "Interview.QuestionPending",
        en: "The consul has not asked the next question yet. Wait for it before answering.",
        uz: "Konsul hali keyingi savolni bermadi. Javob berishdan oldin savolni kuting.",
        ru: "Консул ещё не задал следующий вопрос. Дождитесь его, прежде чем отвечать.");

    public static readonly Error TurnAlreadyAsked = Error.Conflict(
        "Interview.TurnAlreadyAsked",
        en: "The consul has already asked this question.",
        uz: "Konsul bu savolni allaqachon bergan.",
        ru: "Консул уже задал этот вопрос.");

    public static readonly Error NotAiInterview = Error.Conflict(
        "Interview.NotAiInterview",
        en: "This interview is held by a mentor, not by the AI consul.",
        uz: "Bu intervyuni AI konsul emas, mentor o'tkazadi.",
        ru: "Это интервью проводит ментор, а не ИИ-консул.");

    public static readonly Error LimitReached = Error.Conflict(
        "Interview.LimitReached",
        en: "You have used all practice interviews for today. Come back tomorrow.",
        uz: "Bugungi barcha mashq intervyularidan foydalanib bo'ldingiz. Ertaga qayting.",
        ru: "Вы использовали все тренировочные интервью на сегодня. Возвращайтесь завтра.");

    public static readonly Error ProfileRequired = Error.Conflict(
        "Interview.ProfileRequired",
        en: "Complete your profile before starting an interview.",
        uz: "Intervyuni boshlashdan oldin profilingizni to'ldiring.",
        ru: "Заполните профиль, прежде чем начинать интервью.");

    public static readonly Error ConsentMissing = Error.Forbidden(
        "Interview.ConsentMissing",
        en: "Allow AI processing of your answers in your profile to practise with the AI consul.",
        uz: "AI konsul bilan mashq qilish uchun profilingizda javoblaringizni AI qayta ishlashiga ruxsat bering.",
        ru: "Чтобы тренироваться с ИИ-консулом, разрешите в профиле обработку ваших ответов ИИ.");

    public static readonly Error VisaTypeUnavailable = Error.NotFound(
        "Interview.VisaTypeUnavailable",
        en: "Practice interviews for this visa are not available yet.",
        uz: "Bu viza uchun mashq intervyulari hali mavjud emas.",
        ru: "Тренировочные интервью для этой визы пока недоступны.");

    public static readonly Error ModelUnavailable = Error.Failure(
        "Interview.ModelUnavailable",
        en: "The AI consul is not answering right now. Please try again in a minute.",
        uz: "AI konsul hozir javob bermayapti. Bir daqiqadan keyin qayta urinib ko'ring.",
        ru: "ИИ-консул сейчас не отвечает. Попробуйте ещё раз через минуту.");
}
