namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;

using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record VisaTypeResponse(
    Guid Id,
    string Code,
    string Name,
    IReadOnlyList<RequiredDocumentKind> RequiredDocumentKinds);
