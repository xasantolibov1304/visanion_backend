namespace Visanion.Api.Extensions;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Presentation.RateLimiting;

internal static class HealthCheckExtensions
{
    private const string InternalTag = "internal";
    private const string DatabaseCheckName = "database";
    private const string HealthPath = "/health";
    private const string DetailsPath = "/health/details";

    internal static IServiceCollection AddHealthChecksForApi(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddNpgSql(name: DatabaseCheckName, tags: [InternalTag]);

        return services;
    }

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
