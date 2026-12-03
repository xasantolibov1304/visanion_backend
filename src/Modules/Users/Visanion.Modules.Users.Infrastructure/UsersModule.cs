namespace Visanion.Modules.Users.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Billing;
using Visanion.Modules.Users.Application.Abstractions.Catalog;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Events;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Billing;
using Visanion.Modules.Users.Catalog;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.Accounts;
using Visanion.Modules.Users.Infrastructure.Auditing;
using Visanion.Modules.Users.Infrastructure.Authentication;
using Visanion.Modules.Users.Infrastructure.Database;
using Visanion.Modules.Users.Infrastructure.Events;
using Visanion.Modules.Users.Infrastructure.Identity;
using Visanion.Modules.Users.Infrastructure.UserOnboardings;
using Visanion.Modules.Users.Infrastructure.Users;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<UsersDbContext>((_, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Users))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UsersDbContext>());

        services.AddKeycloak(configuration);

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserOnboardingRepository, UserOnboardingRepository>();

        services.AddScoped<IBillingService, BillingService>();
        services.AddScoped<ICatalogService, CatalogService>();

        services.AddScoped<IEventOutbox, EventOutbox>();
        services.AddScoped<IAuditLog, AuditLog>();

        services.AddOutboxProcessor(Schemas.Users);
    }

    private static void AddKeycloak(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(KeycloakOptions.SectionName);
        var keycloak = section.Get<KeycloakOptions>() ?? new KeycloakOptions();

        services.Configure<KeycloakOptions>(section);

        services.AddHttpClient(KeycloakHttp.ClientName, client =>
        {
            if (Uri.TryCreate(keycloak.BaseUrl, UriKind.Absolute, out var baseAddress))
            {
                client.BaseAddress = baseAddress;
            }

            client.Timeout = TimeSpan.FromSeconds(keycloak.TimeoutSeconds);
        });

        services.AddSingleton<KeycloakTokenEndpoint>();
        services.AddSingleton<KeycloakServiceAccount>();
        services.AddSingleton<KeycloakAdminApi>();
        services.AddScoped<KeycloakSessions>();
        services.AddScoped<KeycloakAccounts>();
        services.AddScoped<IIdentityProviderClient, KeycloakIdentityProviderClient>();

        services.AddHealthChecks().AddCheck<KeycloakHealthCheck>(KeycloakHealthCheck.Name);
    }
}
