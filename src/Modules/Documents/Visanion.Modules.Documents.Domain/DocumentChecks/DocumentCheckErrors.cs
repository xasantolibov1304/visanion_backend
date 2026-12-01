namespace Visanion.Modules.Documents.Domain.DocumentChecks;

using Visanion.Common.Domain;

public static class DocumentCheckErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "DocumentCheck.NotFound",
        en: "The document check was not found.",
        uz: "Hujjatlar tekshiruvi topilmadi.",
        ru: "Проверка документов не найдена.");

    public static readonly Error NoReadyDocuments = Error.Conflict(
        "DocumentCheck.NoReadyDocuments",
        en: "There are no read documents for this visa yet. Upload your documents and wait until they are read.",
        uz: "Bu viza uchun hali o'qilgan hujjat yo'q. Hujjatlaringizni yuklang va ular o'qilishini kuting.",
        ru: "Для этой визы пока нет прочитанных документов. Загрузите документы и дождитесь, пока они будут прочитаны.");

    public static readonly Error AlreadyPending = Error.Conflict(
        "DocumentCheck.AlreadyPending",
        en: "Your documents are being checked. Wait until the check is ready.",
        uz: "Hujjatlaringiz tekshirilmoqda. Tekshiruv tayyor bo'lishini kuting.",
        ru: "Ваши документы проверяются. Дождитесь готовности проверки.");

    public static readonly Error FreeCheckUsed = Error.Forbidden(
        "DocumentCheck.FreeCheckUsed",
        en: "You have used your free document check. Choose a package to run more checks.",
        uz: "Tekin hujjat tekshiruvidan foydalanib bo'ldingiz. Yana tekshirish uchun paket tanlang.",
        ru: "Вы уже использовали бесплатную проверку документов. Выберите пакет, чтобы проверять документы дальше.");

    public static readonly Error DailyLimitReached = Error.Conflict(
        "DocumentCheck.DailyLimitReached",
        en: "You have run as many document checks as you can today. You can run another one tomorrow.",
        uz: "Bugun mumkin bo'lgan barcha tekshiruvlardan foydalandingiz. Ertaga yana tekshirishingiz mumkin.",
        ru: "Сегодня вы выполнили максимум проверок документов. Завтра можно будет проверить ещё раз.");

    public static readonly Error Unavailable = Error.NotFound(
        "DocumentCheck.Unavailable",
        en: "Document checks for this visa are not available yet.",
        uz: "Bu viza uchun hujjatlarni tekshirish hali mavjud emas.",
        ru: "Проверка документов для этой визы пока недоступна.");

    public static readonly Error NotPending = Error.Conflict(
        "DocumentCheck.NotPending",
        en: "This document check has already been written.",
        uz: "Bu tekshiruv allaqachon yozilgan.",
        ru: "Эта проверка уже составлена.");

    public static readonly Error ModelUnavailable = Error.Failure(
        "DocumentCheck.ModelUnavailable",
        en: "The AI could not check your documents right now.",
        uz: "AI hozir hujjatlaringizni tekshira olmadi.",
        ru: "ИИ сейчас не смог проверить ваши документы.");

    public static readonly Error ModelOutputInvalid = Error.Failure(
        "DocumentCheck.ModelOutputInvalid",
        en: "The AI wrote a document check that could not be used.",
        uz: "AI yaroqsiz tekshiruv natijasini yozdi.",
        ru: "ИИ составил проверку, которую нельзя использовать.");

    public static readonly Error PromptUnavailable = Error.Failure(
        "DocumentCheck.PromptUnavailable",
        en: "Document checks for this visa are not set up yet.",
        uz: "Bu viza uchun hujjatlarni tekshirish hali sozlanmagan.",
        ru: "Проверка документов для этой визы ещё не настроена.");
}
