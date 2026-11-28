namespace Visanion.Modules.Catalog.Application.VisaTypes;

using Visanion.Modules.Catalog.Domain.VisaTypes;

internal static class RequiredDocumentKindNames
{
    public static IReadOnlyList<RequiredDocumentKind> Parse(IEnumerable<string> names) =>
        [.. names.Select(Enum.Parse<RequiredDocumentKind>)];
}
