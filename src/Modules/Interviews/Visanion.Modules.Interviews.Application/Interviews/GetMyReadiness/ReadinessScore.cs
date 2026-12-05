namespace Visanion.Modules.Interviews.Application.Interviews.GetMyReadiness;

internal static class ReadinessScore
{
    private const int MaxPercent = 100;
    private const int MinRequiredInterviews = 1;

    public static ReadinessResponse Calculate(IReadOnlyList<int> scoresNewestFirst, int requiredInterviews)
    {
        requiredInterviews = Math.Max(requiredInterviews, MinRequiredInterviews);

        if (scoresNewestFirst.Count == 0)
        {
            return new ReadinessResponse(0, 0, requiredInterviews, null, null);
        }

        var averageScore = RecencyWeightedAverage(scoresNewestFirst);
        var practice = Math.Min(scoresNewestFirst.Count, requiredInterviews) / (double)requiredInterviews;
        var percent = (int)Math.Round(averageScore * practice, MidpointRounding.AwayFromZero);

        return new ReadinessResponse(
            Math.Clamp(percent, 0, MaxPercent),
            scoresNewestFirst.Count,
            requiredInterviews,
            (int)Math.Round(averageScore, MidpointRounding.AwayFromZero),
            scoresNewestFirst[0]);
    }

    private static double RecencyWeightedAverage(IReadOnlyList<int> scoresNewestFirst)
    {
        var count = scoresNewestFirst.Count;
        var weightedSum = scoresNewestFirst.Select((score, index) => score * (double)(count - index)).Sum();
        var totalWeight = count * (count + 1) / 2.0;

        return weightedSum / totalWeight;
    }
}
