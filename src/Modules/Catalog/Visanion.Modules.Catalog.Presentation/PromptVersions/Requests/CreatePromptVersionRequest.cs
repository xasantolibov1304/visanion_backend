namespace Visanion.Modules.Catalog.Presentation.PromptVersions.Requests;

using Visanion.Modules.Catalog.Domain.PromptVersions;

internal sealed record CreatePromptVersionRequest
{
    public PromptPurpose Purpose { get; init; }
    public Guid VisaTypeId { get; init; }
    public string Text { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
