namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterviews;

using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record InterviewFilter(string? VisaTypeCode = null, InterviewStatus? Status = null)
{
    public static readonly InterviewFilter None = new();
}
