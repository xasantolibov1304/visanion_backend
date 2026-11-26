namespace Visanion.Common.Application.Validation;

using System.Globalization;
using System.Text.Json;
using FluentValidation;
using FluentValidation.Internal;
using FluentValidation.Results;
using Visanion.Common.Domain;

internal static class ValidationFailureMapper
{
    private const char PathSeparator = '.';

    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");
    private static readonly CultureInfo Uzbek = CultureInfo.GetCultureInfo("uz-Latn-UZ");
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru");

    internal static ValidationError ToValidationError(IEnumerable<ValidationFailure> failures) =>
        new([.. failures.Select(ToFieldError)]);

    private static FieldError ToFieldError(ValidationFailure failure)
    {
        var field = ToFieldName(failure.PropertyName);

        return failure.CustomState is Error error
            ? new FieldError(field, error.Code, error.Message)
            : new FieldError(field, failure.ErrorCode, Localize(failure));
    }

    private static LocalizedMessage Localize(ValidationFailure failure) =>
        new(
            Format(failure, English),
            Format(failure, Uzbek),
            Format(failure, Russian));

    private static string Format(ValidationFailure failure, CultureInfo culture)
    {
        var template = ValidatorOptions.Global.LanguageManager.GetString(failure.ErrorCode, culture);
        if (string.IsNullOrEmpty(template))
        {
            return failure.ErrorMessage;
        }

        var formatter = new MessageFormatter();
        foreach (var (key, value) in failure.FormattedMessagePlaceholderValues ?? [])
        {
            formatter.AppendArgument(key, value);
        }

        return formatter.BuildMessage(template);
    }

    private static string ToFieldName(string propertyName) =>
        string.Join(
            PathSeparator,
            propertyName.Split(PathSeparator).Select(JsonNamingPolicy.CamelCase.ConvertName));
}
