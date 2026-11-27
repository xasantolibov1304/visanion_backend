namespace Visanion.Modules.Interviews.Presentation.Interviews.Requests;

internal sealed record SubmitAnswerRequest
{
    public string Text { get; init; } = string.Empty;
}
