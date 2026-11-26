namespace Visanion.Modules.Catalog.Application.PromptVersions.GetActivePrompt;

public sealed record ActivePromptResponse(Guid Id, int Version, string Text);
