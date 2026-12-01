namespace Visanion.Modules.Catalog.Application.VisaTypes;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Application.DocumentTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal static class RequiredDocumentTypeRules
{
    public static IRuleBuilderOptions<T, TCodes> RequiredDocumentTypes<T, TCodes>(this IRuleBuilder<T, TCodes> rule)
        where TCodes : IReadOnlyCollection<string>? =>
        rule
            .Must(codes => codes is null || codes.All(IsCode)).WithError(VisaTypeErrors.RequiredDocumentTypeUnknown)
            .Must(codes => codes is null || codes.Distinct(StringComparer.Ordinal).Count() == codes.Count)
            .WithError(VisaTypeErrors.RequiredDocumentTypeDuplicate);

    private static bool IsCode(string code) =>
        !string.IsNullOrEmpty(code) && code.Length <= DocumentTypeLimits.CodeMaxLength;
}
