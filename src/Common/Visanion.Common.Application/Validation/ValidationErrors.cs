namespace Visanion.Common.Application.Validation;

using Visanion.Common.Domain;

public static class ValidationErrors
{
    public static readonly Error CountryCode = Error.Problem(
        "Validation.CountryCode",
        en: "Choose a country from the list.",
        uz: "Ro'yxatdan davlatni tanlang.",
        ru: "Выберите страну из списка.");

    public static readonly Error LanguageCode = Error.Problem(
        "Validation.LanguageCode",
        en: "Choose one of the supported languages: Uzbek, Russian or English.",
        uz: "Qo'llab-quvvatlanadigan tillardan birini tanlang: o'zbek, rus yoki ingliz.",
        ru: "Выберите один из поддерживаемых языков: узбекский, русский или английский.");

    public static readonly Error TimeZone = Error.Problem(
        "Validation.TimeZone",
        en: "Choose a time zone from the list.",
        uz: "Ro'yxatdan vaqt mintaqasini tanlang.",
        ru: "Выберите часовой пояс из списка.");

    public static readonly Error CurrencyCode = Error.Problem(
        "Validation.CurrencyCode",
        en: "Use a three-letter ISO 4217 currency code, for example UZS.",
        uz: "Uch harfli ISO 4217 valyuta kodidan foydalaning, masalan UZS.",
        ru: "Используйте трёхбуквенный код валюты ISO 4217, например UZS.");
}
