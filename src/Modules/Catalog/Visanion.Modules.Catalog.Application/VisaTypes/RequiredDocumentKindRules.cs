namespace Visanion.Modules.Catalog.Application.VisaTypes;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal static class RequiredDocumentKindRules
{
    public static IRuleBuilderOptions<T, TKinds> RequiredDocumentKinds<T, TKinds>(this IRuleBuilder<T, TKinds> rule)
        where TKinds : IReadOnlyCollection<RequiredDocumentKind>? =>
        rule
            .Must(kinds => kinds is null || kinds.All(Enum.IsDefined)).WithError(VisaTypeErrors.RequiredDocumentKindInvalid)
            .Must(kinds => kinds is null || kinds.Distinct().Count() == kinds.Count).WithError(VisaTypeErrors.RequiredDocumentKindDuplicate);
}
