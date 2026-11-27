namespace Visanion.Modules.Documents.Application.Documents.Prompts;

using Visanion.Common.Application.Ai;

public sealed record ExtractionRequest(Guid PromptVersionId, ModelRequest ModelRequest);
