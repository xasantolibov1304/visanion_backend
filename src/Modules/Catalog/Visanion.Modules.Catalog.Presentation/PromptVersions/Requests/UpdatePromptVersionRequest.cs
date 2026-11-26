namespace Visanion.Modules.Catalog.Presentation.PromptVersions.Requests;

internal sealed record UpdatePromptVersionRequest
{
    public string Text { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
