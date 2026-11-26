namespace Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersions;

using Visanion.Modules.Catalog.Domain.PromptVersions;

public sealed record PromptVersionSummaryResponse(
    Guid Id,
    PromptPurpose Purpose,
    Guid VisaTypeId,
    int Version,
    PromptVersionStatus Status,
    string Description,
    DateTime CreatedOnUtc,
    DateTime? ActivatedOnUtc);
