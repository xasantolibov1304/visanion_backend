namespace Visanion.Common.Presentation.RateLimiting;

public static class RateLimitPolicies
{
    public const string Public = "public";
    public const string Authentication = "authentication";
    public const string Ai = "ai";

    public static readonly IReadOnlyCollection<string> All = [Public, Authentication, Ai];
}
