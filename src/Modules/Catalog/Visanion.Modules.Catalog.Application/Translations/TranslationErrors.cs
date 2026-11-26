namespace Visanion.Modules.Catalog.Application.Translations;

using Visanion.Common.Domain;

public static class TranslationErrors
{
    public static readonly Error EnglishMissing = Error.Problem(
        "Translation.EnglishMissing",
        en: "Add an English text. It is shown when a translation is missing.",
        uz: "Inglizcha matnni qo'shing. Tarjima bo'lmasa, u ko'rsatiladi.",
        ru: "Добавьте текст на английском. Он показывается, если перевода нет.");

    public static readonly Error TextEmpty = Error.Problem(
        "Translation.TextEmpty",
        en: "Fill in the text for every language you added.",
        uz: "Qo'shilgan har bir til uchun matnni to'ldiring.",
        ru: "Заполните текст для каждого добавленного языка.");

    public static readonly Error TextTooLong = Error.Problem(
        "Translation.TextTooLong",
        en: "One of the texts is too long. Please shorten it.",
        uz: "Matnlardan biri juda uzun. Iltimos, qisqartiring.",
        ru: "Один из текстов слишком длинный. Пожалуйста, сократите его.");
}
