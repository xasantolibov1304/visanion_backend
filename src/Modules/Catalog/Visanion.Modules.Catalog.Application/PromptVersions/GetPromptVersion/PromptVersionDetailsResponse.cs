namespace Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersion;

using Visanion.Modules.Catalog.Domain.PromptVersions;

public sealed record PromptVersionDetailsResponse(
    Guid Id,
    PromptPurpose Purpose,
    Guid VisaTypeId,
    int Version,
    PromptVersionStatus Status,
    string Text,
    string Description,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc,
    DateTime? ActivatedOnUtc,
    DateTime? RetiredOnUtc);
