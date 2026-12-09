namespace Visanion.Modules.Catalog.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.Questions;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Domain.VisaTypes;
using Visanion.Modules.Catalog.Infrastructure.Countries;
using Visanion.Modules.Catalog.Infrastructure.CountryTranslations;
using Visanion.Modules.Catalog.Infrastructure.DocumentTypes;
using Visanion.Modules.Catalog.Infrastructure.DocumentTypeTranslations;
using Visanion.Modules.Catalog.Infrastructure.PromptVersions;
using Visanion.Modules.Catalog.Infrastructure.Questions;
using Visanion.Modules.Catalog.Infrastructure.QuestionTranslations;
using Visanion.Modules.Catalog.Infrastructure.SuccessStories;
using Visanion.Modules.Catalog.Infrastructure.SuccessStoryTranslations;
using Visanion.Modules.Catalog.Infrastructure.VisaTypes;
using Visanion.Modules.Catalog.Infrastructure.VisaTypeTranslations;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Country> Countries { get; set; }

    internal DbSet<VisaType> VisaTypes { get; set; }

    internal DbSet<DocumentType> DocumentTypes { get; set; }

    internal DbSet<Question> Questions { get; set; }

    internal DbSet<PromptVersion> PromptVersions { get; set; }

    internal DbSet<SuccessStory> SuccessStories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Catalog);

        modelBuilder.ApplyConfiguration(new CountryConfiguration());
        modelBuilder.ApplyConfiguration(new CountryTranslationConfiguration());
        modelBuilder.ApplyConfiguration(new VisaTypeConfiguration());
        modelBuilder.ApplyConfiguration(new VisaTypeTranslationConfiguration());
        modelBuilder.ApplyConfiguration(new DocumentTypeConfiguration());
        modelBuilder.ApplyConfiguration(new DocumentTypeTranslationConfiguration());
        modelBuilder.ApplyConfiguration(new QuestionConfiguration());
        modelBuilder.ApplyConfiguration(new QuestionTranslationConfiguration());
        modelBuilder.ApplyConfiguration(new PromptVersionConfiguration());
        modelBuilder.ApplyConfiguration(new SuccessStoryConfiguration());
        modelBuilder.ApplyConfiguration(new SuccessStoryTranslationConfiguration());
    }
}
