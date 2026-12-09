namespace Visanion.Modules.Catalog.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Catalog.Application;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.Questions;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Domain.VisaTypes;
using Visanion.Modules.Catalog.Infrastructure.Countries;
using Visanion.Modules.Catalog.Infrastructure.Database;
using Visanion.Modules.Catalog.Infrastructure.DocumentTypes;
using Visanion.Modules.Catalog.Infrastructure.PromptVersions;
using Visanion.Modules.Catalog.Infrastructure.Questions;
using Visanion.Modules.Catalog.Infrastructure.SuccessStories;
using Visanion.Modules.Catalog.Infrastructure.VisaTypes;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CatalogDbContext>((_, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Catalog))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CatalogDbContext>());

        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IVisaTypeRepository, VisaTypeRepository>();
        services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
        services.AddScoped<IQuestionRepository, QuestionRepository>();
        services.AddScoped<IPromptVersionRepository, PromptVersionRepository>();
        services.AddScoped<ISuccessStoryRepository, SuccessStoryRepository>();

        services.Configure<CatalogOptions>(configuration.GetSection(CatalogOptions.SectionName));
    }
}
