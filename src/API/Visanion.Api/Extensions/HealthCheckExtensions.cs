namespace Visanion.Api.Extensions;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Presentation.RateLimiting;

internal static class HealthCheckExtensions
{
    internal const string InternalTag = "internal";

    private const string HealthPath = "/health";
    private const string DetailsPath = "/health/details";

    internal static WebApplication MapHealthEndpoints(this WebApplication app)
    {
        app.MapHealthChecks(HealthPath, new HealthCheckOptions
            {
                Predicate = registration => registration.Tags.Contains(InternalTag)
            })
            .RequireRateLimiting(RateLimitPolicies.Public);

        app.MapHealthChecks(DetailsPath)
            .RequireAuthorization(Policies.Admin);

        return app;
    }
}
