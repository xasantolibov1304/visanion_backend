namespace Visanion.Modules.Catalog.Application.VisaTypes;

using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal static class RequiredDocumentTypeCheck
{
    internal static async Task<Result> EnsureKnownAsync(
        IDocumentTypeRepository documentTypes,
        IReadOnlyCollection<string>? codes,
        CancellationToken cancellationToken) =>
        codes is null || codes.Count == 0 || await documentTypes.AllExistAsync(codes, cancellationToken)
            ? Result.Success()
            : Result.Failure(VisaTypeErrors.RequiredDocumentTypeUnknown);
}
