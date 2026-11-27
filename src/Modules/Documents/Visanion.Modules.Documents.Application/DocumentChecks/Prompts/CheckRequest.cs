namespace Visanion.Modules.Documents.Application.DocumentChecks.Prompts;

using Visanion.Common.Application.Ai;

public sealed record CheckRequest(Guid PromptVersionId, ModelRequest ModelRequest);
