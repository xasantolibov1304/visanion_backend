namespace Visanion.Modules.Interviews.Application.Interviews.GetInterviews;

using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record AdminInterviewFilter(Guid? UserId = null, string? VisaTypeCode = null, InterviewStatus? Status = null)
{
    public static readonly AdminInterviewFilter None = new();
}
