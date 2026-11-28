namespace Visanion.Modules.Audit.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.EventBus;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Audit.Application.Abstractions.Data;
using Visanion.Modules.Audit.Domain.AuditEntries;
using Visanion.Modules.Audit.Infrastructure.AuditEntries;
using Visanion.Modules.Audit.Infrastructure.Database;

public static class AuditModule
{
    public static IServiceCollection AddAuditModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        services.AddIntegrationEventHandlers(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AuditDbContext>((_, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Audit))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AuditDbContext>());

        services.AddScoped<IAuditEntryRepository, AuditEntryRepository>();
    }
}
