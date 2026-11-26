namespace Visanion.Api.Extensions;

using System.Threading.RateLimiting;
using Visanion.Common.Presentation.RateLimiting;

internal static class RateLimitingExtensions
{
    private const string SectionName = "RateLimiting";

    internal static IServiceCollection AddRateLimitPolicies(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        var publicLimit = section.GetSection(RateLimitPolicies.Public).Get<FixedWindowLimit>()
                          ?? throw new InvalidOperationException("Rate limit configuration for the public policy is missing");

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(RateLimitPolicies.Public, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => publicLimit.ToOptions()));
        });

        return services;
    }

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
