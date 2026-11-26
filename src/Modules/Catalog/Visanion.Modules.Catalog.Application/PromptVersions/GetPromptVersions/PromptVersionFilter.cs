namespace Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersions;

using Visanion.Modules.Catalog.Domain.PromptVersions;

public sealed record PromptVersionFilter(
    PromptPurpose? Purpose = null,
    Guid? VisaTypeId = null,
    PromptVersionStatus? Status = null)
{
    public static readonly PromptVersionFilter None = new();
}
