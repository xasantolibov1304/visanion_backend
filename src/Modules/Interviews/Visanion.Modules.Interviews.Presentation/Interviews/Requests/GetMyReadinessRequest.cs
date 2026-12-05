namespace Visanion.Modules.Interviews.Presentation.Interviews.Requests;

internal sealed record GetMyReadinessRequest
{
    public string? VisaTypeCode { get; init; }
}
