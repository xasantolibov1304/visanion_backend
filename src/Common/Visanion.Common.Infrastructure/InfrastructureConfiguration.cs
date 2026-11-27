namespace Visanion.Common.Infrastructure;

using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Infrastructure.Ai;
using Visanion.Common.Infrastructure.Clock;
using Visanion.Common.Infrastructure.Data;
using Visanion.Common.Infrastructure.EventBus;
using Visanion.Common.Infrastructure.Files;
using Visanion.Common.Infrastructure.Outbox;

public static class InfrastructureConfiguration
{
    private const string DatabaseConnectionName = "Database";
    private const string HangfireSchema = "hangfire";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:Database must be configured");
        }

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddHttpContextAccessor();
        services.AddScoped<ITimeZoneContext, TimeZoneContext>();

        services.AddSingleton(NpgsqlDataSource.Create(connectionString));
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        services.AddSingleton<IntegrationEventDispatcher>();
        services.Configure<OutboxOptions>(configuration.GetSection(OutboxOptions.SectionName));

        services.AddHangfire(hangfire => hangfire
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(
                storage => storage.UseNpgsqlConnection(connectionString),
                new PostgreSqlStorageOptions { SchemaName = HangfireSchema }));

        services.AddHangfireServer();

        services.AddLanguageModel(configuration);

        services.AddFileStorage(configuration);

        return services;
    }
}
