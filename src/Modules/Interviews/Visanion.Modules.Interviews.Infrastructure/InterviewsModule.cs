namespace Visanion.Modules.Interviews.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Catalog;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Infrastructure.Authentication;
using Visanion.Modules.Interviews.Infrastructure.Billing;
using Visanion.Modules.Interviews.Infrastructure.Database;
using Visanion.Modules.Interviews.Infrastructure.Events;
using Visanion.Modules.Interviews.Infrastructure.Interviews;
using Visanion.Modules.Interviews.Users;

public static class InterviewsModule
{
    public static IServiceCollection AddInterviewsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<InterviewsDbContext>((_, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Interviews))
                .UseSnakeCaseNamingConvention());

        services.Configure<InterviewOptions>(configuration.GetSection(InterviewOptions.SectionName));

        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<InterviewsDbContext>());

        services.AddScoped<IInterviewRepository, InterviewRepository>();
        services.AddScoped<IEventOutbox, EventOutbox>();
        services.AddScoped<ConsulRequestBuilder>();

        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IBillingService, DailyLimitBillingService>();

        services.AddOutboxProcessor(Schemas.Interviews);
    }
}
