namespace Visanion.Modules.Documents.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.EventBus;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Application.Abstractions.Auditing;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Billing;
using Visanion.Modules.Documents.Application.Abstractions.Catalog;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Documents.Application.DocumentChecks.Prompts;
using Visanion.Modules.Documents.Application.Documents.Prompts;
using Visanion.Modules.Documents.Billing;
using Visanion.Modules.Documents.Catalog;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;
using Visanion.Modules.Documents.Infrastructure.Auditing;
using Visanion.Modules.Documents.Infrastructure.Authentication;
using Visanion.Modules.Documents.Infrastructure.Database;
using Visanion.Modules.Documents.Infrastructure.DocumentChecks;
using Visanion.Modules.Documents.Infrastructure.Documents;
using Visanion.Modules.Documents.Infrastructure.DocumentUsages;
using Visanion.Modules.Documents.Infrastructure.Events;
using Visanion.Modules.Documents.Infrastructure.Jobs;
using Visanion.Modules.Documents.Users;

public static class DocumentsModule
{
    public static IServiceCollection AddDocumentsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        services.AddIntegrationEventHandlers(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DocumentsDbContext>((_, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Documents))
                .UseSnakeCaseNamingConvention());

        services.Configure<DocumentOptions>(configuration.GetSection(DocumentOptions.SectionName));

        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<DocumentsDbContext>());

        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IDocumentCheckRepository, DocumentCheckRepository>();
        services.AddScoped<IDocumentUsageRepository, DocumentUsageRepository>();
        services.AddScoped<IEventOutbox, EventOutbox>();
        services.AddScoped<IAuditLog, AuditLog>();
        services.AddScoped<ExtractionRequestBuilder>();
        services.AddScoped<CheckRequestBuilder>();

        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IBillingService, BillingService>();

        services.AddScoped<PurgeExpiredDocumentFilesJob>();
        services.AddHostedService<DocumentJobsRegistrar>();

        services.AddOutboxProcessor(Schemas.Documents);
    }
}
