namespace Visanion.Modules.Interviews.Presentation.Interviews.Requests;

using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed record GetMyInterviewsRequest
{
    public int? First { get; init; }
    public int? Rows { get; init; }
    public string? SortField { get; init; }
    public int? SortOrder { get; init; }

    public string? VisaTypeCode { get; init; }
    public InterviewStatus? Status { get; init; }
}
