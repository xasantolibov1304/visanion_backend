namespace Visanion.Modules.Interviews.Application.Interviews.GetMyReadiness;

public sealed record ReadinessResponse(
    int Percent,
    int CountedInterviews,
    int RequiredInterviews,
    int? AverageScore,
    int? LatestScore);
