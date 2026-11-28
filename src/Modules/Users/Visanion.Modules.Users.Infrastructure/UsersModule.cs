namespace Visanion.Modules.Users.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Catalog;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Events;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Catalog;
using Visanion.Modules.Users.Domain.Sessions;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.Auditing;
using Visanion.Modules.Users.Infrastructure.Authentication;
using Visanion.Modules.Users.Infrastructure.Database;
using Visanion.Modules.Users.Infrastructure.Events;
using Visanion.Modules.Users.Infrastructure.Identity;
using Visanion.Modules.Users.Infrastructure.Sessions;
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

        services.AddIdentityCore<Account>(IdentitySettings.Configure)
            .AddEntityFrameworkStores<UsersDbContext>();

        services.Configure<TokenLifetimeOptions>(configuration.GetSection(AuthenticationOptions.SectionName));

        services.AddScoped<IIdentityProvider, IdentityProvider>();
        services.AddSingleton<IAccessTokenIssuer, AccessTokenIssuer>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IUserOnboardingRepository, UserOnboardingRepository>();

        services.AddScoped<ICatalogService, CatalogService>();

        services.AddScoped<IEventOutbox, EventOutbox>();
        services.AddScoped<IAuditLog, AuditLog>();

        services.AddOutboxProcessor(Schemas.Users);
    }
}
