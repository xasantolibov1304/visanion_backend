namespace Visanion.Api.Extensions;

using System.Threading.RateLimiting;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Presentation.RateLimiting;

internal static class RateLimitingExtensions
{
    private const string SectionName = "RateLimiting";

    internal static IServiceCollection AddRateLimitPolicies(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        var limits = RateLimitPolicies.All.ToDictionary(
            policy => policy,
            policy => section.GetSection(policy).Get<FixedWindowLimit>()
                      ?? throw new InvalidOperationException($"Rate limit configuration for the {policy} policy is missing"));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            foreach (var (policy, limit) in limits)
            {
                options.AddPolicy(policy, httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        PartitionKey(httpContext),
                        _ => limit.ToOptions()));
            }
        });

        return services;
    }

    private static string PartitionKey(HttpContext httpContext) =>
        httpContext.User.GetUserId()?.ToString() ?? httpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;

    private sealed record FixedWindowLimit(int PermitLimit, int WindowSeconds)
    {
        public FixedWindowRateLimiterOptions ToOptions() =>
            new()
            {
                PermitLimit = PermitLimit,
                Window = TimeSpan.FromSeconds(WindowSeconds),
                QueueLimit = 0
            };
    }
}
