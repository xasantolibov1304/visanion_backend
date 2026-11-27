namespace Visanion.Modules.Interviews.Presentation.Interviews.Requests;

using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed record StartInterviewRequest
{
    public string CountryCode { get; init; } = string.Empty;
    public string VisaTypeCode { get; init; } = string.Empty;
    public string Language { get; init; } = string.Empty;
    public string? FeedbackLanguage { get; init; }
    public InterviewDifficulty Difficulty { get; init; }
    public InterviewMode Mode { get; init; } = InterviewMode.Text;
}
