namespace Visanion.Common.Application.Validation;

using System.Globalization;
using System.Text.RegularExpressions;
using FluentValidation;
using Visanion.Common.Application.Localization;
using Visanion.Common.Domain;

public static partial class RuleBuilderExtensions
{
    private static readonly Lazy<HashSet<string>> CurrencyCodes = new(() =>
    [
        .. CultureInfo.GetCultures(CultureTypes.SpecificCultures)
            .Where(culture => !string.IsNullOrEmpty(culture.Name))
            .Select(culture => new RegionInfo(culture.Name).ISOCurrencySymbol)
    ]);

    public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule,
        Error error) =>
        rule
            .WithErrorCode(error.Code)
            .WithMessage(error.Message.En)
            .WithState(_ => error);

    public static IRuleBuilderOptions<T, string?> CountryCode<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => string.IsNullOrEmpty(value) || IsCountryCode(value)).WithError(ValidationErrors.CountryCode);

    public static IRuleBuilderOptions<T, string?> LanguageCode<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => string.IsNullOrEmpty(value) || Locales.All.Contains(value)).WithError(ValidationErrors.LanguageCode);

    public static IRuleBuilderOptions<T, string?> TimeZone<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => string.IsNullOrEmpty(value) || IsIanaTimeZone(value)).WithError(ValidationErrors.TimeZone);

    public static IRuleBuilderOptions<T, string?> CurrencyCode<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => string.IsNullOrEmpty(value) || IsCurrencyCode(value)).WithError(ValidationErrors.CurrencyCode);

    private static bool IsCurrencyCode(string value) => Alpha3().IsMatch(value) && CurrencyCodes.Value.Contains(value);

    private static bool IsCountryCode(string value)
    {
        if (!Alpha2().IsMatch(value))
        {
            return false;
        }

        try
        {
            return new RegionInfo(value).TwoLetterISORegionName == value;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private static bool IsIanaTimeZone(string value) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(value, out var timeZone) && timeZone.HasIanaId;

    [GeneratedRegex("^[A-Z]{2}$")]
    private static partial Regex Alpha2();

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex Alpha3();
}
