namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using Visanion.Common.Application.Ai;

public sealed record FeedbackRequest(Guid PromptVersionId, ModelRequest ModelRequest);
