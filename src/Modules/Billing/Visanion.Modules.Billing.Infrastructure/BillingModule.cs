namespace Visanion.Modules.Billing.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.EventBus;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Billing.Application;
using Visanion.Modules.Billing.Application.Abstractions.Authentication;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Application.Abstractions.Users;
using Visanion.Modules.Billing.Domain.AiUsageRecords;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Domain.Packages;
using Visanion.Modules.Billing.Domain.UsageLimits;
using Visanion.Modules.Billing.Infrastructure.AiUsageRecords;
using Visanion.Modules.Billing.Infrastructure.Authentication;
using Visanion.Modules.Billing.Infrastructure.BillingAccounts;
using Visanion.Modules.Billing.Infrastructure.Database;
using Visanion.Modules.Billing.Infrastructure.InterviewCharges;
using Visanion.Modules.Billing.Infrastructure.Packages;
using Visanion.Modules.Billing.Infrastructure.UsageLimits;
using Visanion.Modules.Billing.Users;

public static class BillingModule
{
    public static IServiceCollection AddBillingModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        services.AddIntegrationEventHandlers(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BillingDbContext>((_, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Billing))
                .UseSnakeCaseNamingConvention());

        services.Configure<BillingOptions>(configuration.GetSection(BillingOptions.SectionName));

        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BillingDbContext>());

        services.AddScoped<IPackageRepository, PackageRepository>();
        services.AddScoped<IUsageLimitRepository, UsageLimitRepository>();
        services.AddScoped<IBillingAccountRepository, BillingAccountRepository>();
        services.AddScoped<IInterviewChargeRepository, InterviewChargeRepository>();
        services.AddScoped<IAiUsageRecordRepository, AiUsageRecordRepository>();

        services.AddScoped<IUsersService, UsersService>();
    }
}
