namespace Visanion.Modules.Documents.Domain.Documents;

using Visanion.Common.Domain;

public static class DocumentErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Document.NotFound",
        en: "The document was not found.",
        uz: "Hujjat topilmadi.",
        ru: "Документ не найден.");

    public static readonly Error ConsentMissing = Error.Forbidden(
        "Document.ConsentMissing",
        en: "Allow AI processing in your profile so the AI can read your documents.",
        uz: "AI hujjatlaringizni o'qiy olishi uchun profilingizda AI orqali ishlov berishga ruxsat bering.",
        ru: "Разрешите обработку данных ИИ в профиле, чтобы ИИ мог прочитать ваши документы.");

    public static readonly Error PaidPlanRequired = Error.Forbidden(
        "Document.PaidPlanRequired",
        en: "Document checks are part of the paid packages. Choose a package to upload documents.",
        uz: "Hujjatlarni tekshirish pullik paketlarga kiradi. Hujjat yuklash uchun paket tanlang.",
        ru: "Проверка документов входит в платные пакеты. Выберите пакет, чтобы загружать документы.");

    public static readonly Error FreeUploadUsed = Error.Forbidden(
        "Document.FreeUploadUsed",
        en: "You have used your free document upload. Choose a package to upload more documents.",
        uz: "Tekin hujjat yuklash imkoniyatidan foydalanib bo'ldingiz. Ko'proq hujjat yuklash uchun paket tanlang.",
        ru: "Вы уже использовали бесплатную загрузку документа. Выберите пакет, чтобы загружать больше документов.");

    public static readonly Error DailyLimitReached = Error.Conflict(
        "Document.DailyLimitReached",
        en: "You have uploaded as many documents as you can today. You can upload more tomorrow.",
        uz: "Bugun yuklash mumkin bo'lgan barcha hujjatlarni yukladingiz. Ertaga yana yuklashingiz mumkin.",
        ru: "Сегодня вы загрузили максимум документов. Завтра можно будет загрузить ещё.");

    public static readonly Error FileEmpty = Error.Problem(
        "Document.FileEmpty",
        en: "The file is empty. Choose the document file again.",
        uz: "Fayl bo'sh. Hujjat faylini qaytadan tanlang.",
        ru: "Файл пустой. Выберите файл документа ещё раз.");

    public static readonly Error FileTooLarge = Error.Problem(
        "Document.FileTooLarge",
        en: "The file is too large. Upload a file of up to 10 MB.",
        uz: "Fayl juda katta. Hajmi 10 MB gacha bo'lgan fayl yuklang.",
        ru: "Файл слишком большой. Загрузите файл размером до 10 МБ.");

    public static readonly Error FileTypeUnsupported = Error.Problem(
        "Document.FileTypeUnsupported",
        en: "This file type is not supported. Upload a PDF, JPEG, PNG or WebP file.",
        uz: "Bu fayl turi qo'llab-quvvatlanmaydi. PDF, JPEG, PNG yoki WebP fayl yuklang.",
        ru: "Этот тип файла не поддерживается. Загрузите файл PDF, JPEG, PNG или WebP.");

    public static readonly Error KindUnknown = Error.Problem(
        "Document.KindUnknown",
        en: "Choose the document type from the list.",
        uz: "Hujjat turini ro'yxatdan tanlang.",
        ru: "Выберите тип документа из списка.");

    public static readonly Error KindAlreadyUploaded = Error.Conflict(
        "Document.KindAlreadyUploaded",
        en: "You have already uploaded this document. Delete it first to upload a new file.",
        uz: "Bu hujjatni allaqachon yuklagansiz. Yangi fayl yuklash uchun avval eskisini o'chiring.",
        ru: "Вы уже загрузили этот документ. Чтобы загрузить новый файл, сначала удалите старый.");

    public static readonly Error AnalysisUnavailable = Error.NotFound(
        "Document.AnalysisUnavailable",
        en: "Document checks for this visa are not available yet.",
        uz: "Bu viza uchun hujjatlarni tekshirish hali mavjud emas.",
        ru: "Проверка документов для этой визы пока недоступна.");

    public static readonly Error NotPending = Error.Conflict(
        "Document.NotPending",
        en: "This document has already been read.",
        uz: "Bu hujjat allaqachon o'qilgan.",
        ru: "Этот документ уже прочитан.");

    public static readonly Error FileDeleted = Error.Conflict(
        "Document.FileDeleted",
        en: "The file was deleted after the storage period. The information read from it is still available.",
        uz: "Fayl saqlash muddati tugagach o'chirildi. Undan o'qilgan ma'lumotlar saqlanib qolgan.",
        ru: "Файл удалён по истечении срока хранения. Данные, прочитанные из него, сохранены.");

    public static readonly Error ModelUnavailable = Error.Failure(
        "Document.ModelUnavailable",
        en: "The AI could not read your document right now.",
        uz: "AI hozir hujjatingizni o'qiy olmadi.",
        ru: "ИИ сейчас не смог прочитать ваш документ.");

    public static readonly Error ModelOutputInvalid = Error.Failure(
        "Document.ModelOutputInvalid",
        en: "The AI read the document but its answer could not be used.",
        uz: "AI hujjatni o'qidi, lekin uning javobidan foydalanib bo'lmadi.",
        ru: "ИИ прочитал документ, но его ответ нельзя использовать.");

    public static readonly Error PromptUnavailable = Error.Failure(
        "Document.PromptUnavailable",
        en: "Reading documents for this visa is not set up yet.",
        uz: "Bu viza uchun hujjatlarni o'qish hali sozlanmagan.",
        ru: "Чтение документов для этой визы ещё не настроено.");
}
