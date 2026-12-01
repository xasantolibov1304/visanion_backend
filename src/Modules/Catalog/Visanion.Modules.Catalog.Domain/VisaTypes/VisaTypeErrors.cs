namespace Visanion.Modules.Catalog.Domain.VisaTypes;

using Visanion.Common.Domain;

public static class VisaTypeErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "VisaType.NotFound",
        en: "The visa type was not found.",
        uz: "Viza turi topilmadi.",
        ru: "Тип визы не найден.");

    public static readonly Error CodeTaken = Error.Conflict(
        "VisaType.CodeTaken",
        en: "This country already has a visa type with this code.",
        uz: "Bu davlatda shu kodli viza turi allaqachon bor.",
        ru: "У этой страны уже есть тип визы с таким кодом.");

    public static readonly Error CodeInvalid = Error.Problem(
        "VisaType.CodeInvalid",
        en: "Use capital Latin letters and digits for the visa code, optionally joined by \"/\" or \"-\" (for example F-1 or B1/B2).",
        uz: "Viza kodi uchun katta lotin harflari va raqamlardan foydalaning, ularni \"/\" yoki \"-\" bilan ajratish mumkin (masalan, F-1 yoki B1/B2).",
        ru: "Используйте в коде визы заглавные латинские буквы и цифры, при необходимости через \"/\" или \"-\" (например, F-1 или B1/B2).");

    public static readonly Error RequiredDocumentTypeUnknown = Error.Problem(
        "VisaType.RequiredDocumentTypeUnknown",
        en: "Choose required documents from the document types in the catalog.",
        uz: "Majburiy hujjatlarni katalogdagi hujjat turlaridan tanlang.",
        ru: "Выберите обязательные документы из типов документов в каталоге.");

    public static readonly Error RequiredDocumentTypeDuplicate = Error.Problem(
        "VisaType.RequiredDocumentTypeDuplicate",
        en: "Each required document can be listed only once.",
        uz: "Har bir majburiy hujjat ro'yxatda faqat bir marta bo'lishi mumkin.",
        ru: "Каждый обязательный документ можно указать только один раз.");
}
