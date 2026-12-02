namespace Visanion.Modules.Billing.Domain.Packages;

using Visanion.Common.Domain;

public static class PackageErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Package.NotFound",
        en: "The package was not found.",
        uz: "Paket topilmadi.",
        ru: "Пакет не найден.");

    public static readonly Error CodeTaken = Error.Conflict(
        "Package.CodeTaken",
        en: "A package with this code already exists.",
        uz: "Bunday kodli paket allaqachon mavjud.",
        ru: "Пакет с таким кодом уже существует.");

    public static readonly Error CodeInvalid = Error.Problem(
        "Package.CodeInvalid",
        en: "Use lowercase Latin letters, digits and hyphens for the code, for example starter-10.",
        uz: "Kod uchun kichik lotin harflari, raqamlar va chiziqchadan foydalaning, masalan starter-10.",
        ru: "Для кода используйте строчные латинские буквы, цифры и дефис, например starter-10.");

    public static readonly Error CreditsRequired = Error.Problem(
        "Package.CreditsRequired",
        en: "A credit package needs the number of interviews it includes.",
        uz: "Kredit paketida nechta intervyu borligini ko'rsating.",
        ru: "Для пакета кредитов укажите, сколько интервью в него входит.");

    public static readonly Error DailyLimitRequired = Error.Problem(
        "Package.DailyLimitRequired",
        en: "A time pass needs a daily interview limit.",
        uz: "Muddatli paket uchun kunlik intervyu limitini ko'rsating.",
        ru: "Для пакета на срок укажите дневной лимит интервью.");
}
