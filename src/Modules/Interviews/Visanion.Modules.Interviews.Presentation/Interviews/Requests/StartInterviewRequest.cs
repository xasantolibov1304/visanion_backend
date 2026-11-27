namespace Visanion.Modules.Interviews.Presentation.Interviews.Requests;

using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed record StartInterviewRequest
{
    public string CountryCode { get; init; } = string.Empty;
    public string VisaTypeCode { get; init; } = string.Empty;
    public string Language { get; init; } = string.Empty;
    public InterviewDifficulty Difficulty { get; init; }
}
