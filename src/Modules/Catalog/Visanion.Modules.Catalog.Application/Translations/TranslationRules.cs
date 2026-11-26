namespace Visanion.Modules.Catalog.Application.Translations;

using FluentValidation;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Validation;

internal static class TranslationRules
{
    public static IRuleBuilderOptions<T, IReadOnlyDictionary<string, string>> Translations<T>(
        this IRuleBuilderInitial<T, IReadOnlyDictionary<string, string>> rule,
        int maxLength) =>
        rule
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(texts => texts.Keys.All(Locales.All.Contains)).WithError(ValidationErrors.LanguageCode)
            .Must(texts => texts.ContainsKey(Locales.Default)).WithError(TranslationErrors.EnglishMissing)
            .Must(texts => texts.Values.All(text => !string.IsNullOrWhiteSpace(text))).WithError(TranslationErrors.TextEmpty)
            .Must(texts => texts.Values.All(text => text.Trim().Length <= maxLength)).WithError(TranslationErrors.TextTooLong);

    public static IReadOnlyDictionary<string, string> Trimmed(this IReadOnlyDictionary<string, string> texts) =>
        texts.ToDictionary(pair => pair.Key, pair => pair.Value.Trim(), StringComparer.Ordinal);
}
