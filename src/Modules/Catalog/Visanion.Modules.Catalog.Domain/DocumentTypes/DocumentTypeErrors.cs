namespace Visanion.Modules.Catalog.Domain.DocumentTypes;

using Visanion.Common.Domain;

public static class DocumentTypeErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "DocumentType.NotFound",
        en: "The document type was not found.",
        uz: "Hujjat turi topilmadi.",
        ru: "Тип документа не найден.");

    public static readonly Error CodeTaken = Error.Conflict(
        "DocumentType.CodeTaken",
        en: "A document type with this code already exists.",
        uz: "Bunday kodli hujjat turi allaqachon mavjud.",
        ru: "Тип документа с таким кодом уже существует.");

    public static readonly Error CodeInvalid = Error.Problem(
        "DocumentType.CodeInvalid",
        en: "Use lowercase Latin letters, digits and hyphens for the code, for example i20-form.",
        uz: "Kod uchun kichik lotin harflari, raqamlar va chiziqchadan foydalaning, masalan i20-form.",
        ru: "Для кода используйте строчные латинские буквы, цифры и дефис, например i20-form.");

    public static readonly Error InUse = Error.Conflict(
        "DocumentType.InUse",
        en: "A visa type still requires this document. Remove it from those visa types first.",
        uz: "Bu hujjatni hali ham qaysidir viza turi talab qiladi. Avval uni o'sha viza turlaridan olib tashlang.",
        ru: "Этот документ всё ещё требуется для некоторых типов виз. Сначала уберите его из этих типов виз.");
}
