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
        en: "You have no practice interviews left. Choose a package to keep practising.",
        uz: "Mashq intervyulari qolmadi. Davom ettirish uchun paket tanlang.",
        ru: "Тренировочные интервью закончились. Выберите пакет, чтобы продолжить практику.");

    public static readonly Error AlreadyInProgress = Error.Conflict(
        "Interview.AlreadyInProgress",
        en: "You already have an interview in progress. Finish it before starting a new one.",
        uz: "Sizda tugallanmagan intervyu bor. Yangisini boshlashdan oldin uni tugating.",
        ru: "У вас уже есть незавершённое интервью. Завершите его, прежде чем начинать новое.");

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

    public static readonly Error SpeechUnavailable = Error.Failure(
        "Interview.SpeechUnavailable",
        en: "Voice mode is not working right now. You can type your answer instead.",
        uz: "Ovozli rejim hozir ishlamayapti. Javobingizni yozib yuborishingiz mumkin.",
        ru: "Голосовой режим сейчас не работает. Вы можете ввести ответ текстом.");

    public static readonly Error SpeechNotRecognized = Error.Problem(
        "Interview.SpeechNotRecognized",
        en: "We could not make out any words in the recording. Please try again a little closer to the microphone.",
        uz: "Yozuvda so'zlarni aniqlay olmadik. Mikrofonga yaqinroq bo'lib, qayta urinib ko'ring.",
        ru: "Не удалось разобрать слова в записи. Попробуйте ещё раз, говоря ближе к микрофону.");

    public static readonly Error AudioFormatUnsupported = Error.Problem(
        "Interview.AudioFormatUnsupported",
        en: "This audio format is not supported. Record in WebM, Ogg, MP3, MP4, WAV, AAC or FLAC.",
        uz: "Bu audio format qo'llab-quvvatlanmaydi. WebM, Ogg, MP3, MP4, WAV, AAC yoki FLAC formatida yozing.",
        ru: "Этот формат аудио не поддерживается. Записывайте в WebM, Ogg, MP3, MP4, WAV, AAC или FLAC.");

    public static readonly Error AudioTooLarge = Error.Problem(
        "Interview.AudioTooLarge",
        en: "The recording is too long. Keep each answer under two minutes.",
        uz: "Yozuv juda uzun. Har bir javobni ikki daqiqadan qisqa qiling.",
        ru: "Запись слишком длинная. Отвечайте не дольше двух минут.");

    public static readonly Error NotVoiceInterview = Error.Conflict(
        "Interview.NotVoiceInterview",
        en: "This interview is held in text. Start a voice interview to talk to the consul.",
        uz: "Bu intervyu matn ko'rinishida o'tadi. Konsul bilan gaplashish uchun ovozli intervyu boshlang.",
        ru: "Это интервью проходит в текстовом виде. Начните голосовое интервью, чтобы говорить с консулом.");

    public static readonly Error FeedbackDiscussionNotIncluded = Error.Conflict(
        "Interview.FeedbackDiscussionNotIncluded",
        en: "Talking through feedback with the consul is not included in the plan this interview was taken with.",
        uz: "Bu intervyu o'tkazilgan tarifda fikr-mulohazani konsul bilan muhokama qilish yo'q.",
        ru: "Тариф, по которому прошло это интервью, не включает обсуждение отзыва с консулом.");

    public static readonly Error FeedbackDiscussionLimitReached = Error.Conflict(
        "Interview.FeedbackDiscussionLimitReached",
        en: "You have used all feedback discussions for this interview.",
        uz: "Bu intervyu uchun fikr-mulohaza muhokamalarining barchasidan foydalanib bo'ldingiz.",
        ru: "Вы использовали все обсуждения отзыва для этого интервью.");

    public static readonly Error LiveSessionEnded = Error.Failure(
        "Interview.LiveSessionEnded",
        en: "The voice connection ended. Reconnect to continue the interview where you left off.",
        uz: "Ovozli ulanish uzildi. Intervyuni to'xtagan joyingizdan davom ettirish uchun qayta ulaning.",
        ru: "Голосовое соединение прервалось. Подключитесь снова, чтобы продолжить интервью с того же места.");

    public static readonly Error QuestionNotAsked = Error.Conflict(
        "Interview.QuestionNotAsked",
        en: "The consul has not asked this question yet.",
        uz: "Konsul bu savolni hali bermagan.",
        ru: "Консул ещё не задал этот вопрос.");

    public static readonly Error TooEarlyToConclude = Error.Conflict(
        "Interview.TooEarlyToConclude",
        en: "The consul has not asked enough questions to end the interview yet.",
        uz: "Konsul intervyuni yakunlash uchun hali yetarlicha savol bermadi.",
        ru: "Консул ещё не задал достаточно вопросов, чтобы завершить интервью.");

    public static readonly Error WarningMissing = Error.Problem(
        "Interview.WarningMissing",
        en: "The consul gave a warning without saying anything.",
        uz: "Konsul hech narsa demasdan ogohlantirish berdi.",
        ru: "Консул вынес предупреждение, ничего не сказав.");
}
