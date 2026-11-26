namespace Visanion.Modules.Catalog.Domain.Countries;

using Visanion.Common.Domain;

public static class CountryErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Country.NotFound",
        en: "The country was not found.",
        uz: "Davlat topilmadi.",
        ru: "Страна не найдена.");

    public static readonly Error CodeTaken = Error.Conflict(
        "Country.CodeTaken",
        en: "This country has already been added.",
        uz: "Bu davlat allaqachon qo'shilgan.",
        ru: "Эта страна уже добавлена.");
}
