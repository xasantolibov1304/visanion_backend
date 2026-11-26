namespace Visanion.Api.Extensions;

using Hangfire;
using Visanion.Common.Application.Authorization;

internal static class BackgroundJobExtensions
{
    private const string DashboardPath = "/hangfire";

    internal static WebApplication MapBackgroundJobsDashboard(this WebApplication app)
    {
        app.MapHangfireDashboard(DashboardPath, new DashboardOptions { Authorization = [] })
            .RequireAuthorization(Policies.Admin);

        return app;
    }
}
