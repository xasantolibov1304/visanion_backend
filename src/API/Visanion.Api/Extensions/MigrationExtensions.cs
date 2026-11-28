namespace Visanion.Api.Extensions;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Audit.Infrastructure.Database;
using Visanion.Modules.Billing.Infrastructure.Database;
using Visanion.Modules.Catalog.Infrastructure.Database;
using Visanion.Modules.Documents.Infrastructure.Database;
using Visanion.Modules.Interviews.Infrastructure.Database;
using Visanion.Modules.Users.Infrastructure.Database;

internal static class MigrationExtensions
{
    private const string ApplyOnStartupKey = "Database:ApplyMigrationsOnStartup";

    internal static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>(ApplyOnStartupKey))
        {
            return;
        }

        await using var scope = app.Services.CreateAsyncScope();

        await ApplyMigrationAsync<UsersDbContext>(scope);
        await ApplyMigrationAsync<CatalogDbContext>(scope);
        await ApplyMigrationAsync<InterviewsDbContext>(scope);
        await ApplyMigrationAsync<BillingDbContext>(scope);
        await ApplyMigrationAsync<DocumentsDbContext>(scope);
        await ApplyMigrationAsync<AuditDbContext>(scope);
    }

    private static async Task ApplyMigrationAsync<TDbContext>(AsyncServiceScope scope)
        where TDbContext : DbContext =>
        await scope.ServiceProvider.GetRequiredService<TDbContext>().Database.MigrateAsync();
}
