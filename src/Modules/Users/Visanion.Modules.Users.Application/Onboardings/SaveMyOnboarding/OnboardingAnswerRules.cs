namespace Visanion.Modules.Users.Application.Onboardings.SaveMyOnboarding;

using System.Globalization;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Catalog;
using Visanion.Modules.Users.Domain.Onboardings;

internal static class OnboardingAnswerRules
{
    private const string DateFormat = "yyyy-MM-dd";
    private const string AnswersField = "answers";

    public static Result<IReadOnlyDictionary<string, string>> Normalize(
        IReadOnlyList<OnboardingQuestionDefinition> questions,
        IReadOnlyDictionary<string, string?> answers)
    {
        var knownKeys = questions.Select(question => question.Key).ToHashSet(StringComparer.Ordinal);

        List<FieldError> errors =
        [
            .. answers.Keys
                .Where(key => !knownKeys.Contains(key))
                .Select(key => FieldErrorFor(key, OnboardingErrors.AnswerUnknown))
        ];

        Dictionary<string, string> normalized = new(StringComparer.Ordinal);

        foreach (var question in questions)
        {
            var value = answers.GetValueOrDefault(question.Key)?.Trim();
            if (string.IsNullOrEmpty(value))
            {
                if (question.IsRequired)
                {
                    errors.Add(FieldErrorFor(question.Key, OnboardingErrors.AnswerRequired));
                }

                continue;
            }

            var normalizedValue = NormalizeValue(question.Kind, value);
            if (normalizedValue is null)
            {
                errors.Add(FieldErrorFor(question.Key, OnboardingErrors.AnswerInvalid));
                continue;
            }

            normalized[question.Key] = normalizedValue;
        }

        return errors.Count == 0
            ? Result.Success<IReadOnlyDictionary<string, string>>(normalized)
            : Result.Failure<IReadOnlyDictionary<string, string>>(new ValidationError(errors));
    }

    private static string? NormalizeValue(OnboardingAnswerKind kind, string value) =>
        kind switch
        {
            OnboardingAnswerKind.Text => value,
            OnboardingAnswerKind.Number => NormalizeNumber(value),
            OnboardingAnswerKind.Date => NormalizeDate(value),
            OnboardingAnswerKind.YesNo => NormalizeYesNo(value),
            _ => null
        };

    private static string? NormalizeNumber(string value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number)
            ? number.ToString(CultureInfo.InvariantCulture)
            : null;

    private static string? NormalizeDate(string value) =>
        DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date.ToString(DateFormat, CultureInfo.InvariantCulture)
            : null;

    private static string? NormalizeYesNo(string value) =>
        bool.TryParse(value, out var yes)
            ? yes.ToString(CultureInfo.InvariantCulture).ToLowerInvariant()
            : null;

    private static FieldError FieldErrorFor(string questionKey, Error error) =>
        new($"{AnswersField}.{questionKey}", error.Code, error.Message);
}
