namespace Visanion.Modules.Interviews.Infrastructure;

using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.Ai;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Infrastructure.EventBus;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Interviews.Application.Abstractions.Auditing;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Billing;
using Visanion.Modules.Interviews.Catalog;
using Visanion.Modules.Interviews.Documents;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.SocketTickets;
using Visanion.Modules.Interviews.Domain.Testimonials;
using Visanion.Modules.Interviews.Infrastructure.Auditing;
using Visanion.Modules.Interviews.Infrastructure.Authentication;
using Visanion.Modules.Interviews.Infrastructure.Database;
using Visanion.Modules.Interviews.Infrastructure.Events;
using Visanion.Modules.Interviews.Infrastructure.FeedbackReports;
using Visanion.Modules.Interviews.Infrastructure.Interviews;
using Visanion.Modules.Interviews.Infrastructure.Jobs;
using Visanion.Modules.Interviews.Infrastructure.SocketTickets;
using Visanion.Modules.Interviews.Infrastructure.Testimonials;
using Visanion.Modules.Interviews.Infrastructure.Speech;
using Visanion.Modules.Interviews.Users;

public static class InterviewsModule
{
    public static IServiceCollection AddInterviewsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        services.AddIntegrationEventHandlers(Presentation.AssemblyReference.Assembly);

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
        services.AddScoped<IAuditLog, AuditLog>();
        services.AddScoped<IFeedbackReportRepository, FeedbackReportRepository>();
        services.AddScoped<ISocketTicketRepository, SocketTicketRepository>();
        services.AddScoped<ITestimonialRepository, TestimonialRepository>();
        services.AddScoped<ConsulRequestBuilder>();
        services.AddScoped<FeedbackRequestBuilder>();
        services.AddScoped<FeedbackDiscussionSetupBuilder>();

        services.AddSpeech(configuration);
        services.AddSocketTickets();

        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IBillingService, BillingService>();
        services.AddScoped<IDocumentsService, DocumentsService>();

        services.AddOutboxProcessor(Schemas.Interviews);
    }

    private static void AddSocketTickets(this IServiceCollection services)
    {
        services.AddAuthentication()
            .AddScheme<AuthenticationSchemeOptions, SocketTicketAuthenticationHandler>(SocketTicketAuthentication.Scheme, null);

        services.AddScoped<PurgeExpiredSocketTicketsJob>();
        services.AddHostedService<InterviewJobsRegistrar>();
    }

    private static void AddSpeech(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(SpeechOptions.SectionName);
        var speech = section.Get<SpeechOptions>() ?? new SpeechOptions();
        var gemini = configuration.GetSection(AiOptions.SectionName).Get<AiOptions>()?.Gemini ?? new AiProviderOptions();

        services.Configure<SpeechOptions>(section);

        services.AddHttpClient<GeminiSpeechClient>(client =>
        {
            client.BaseAddress = new Uri(gemini.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(speech.TimeoutSeconds);
        });

        services.AddScoped<ISpeechToText, GeminiSpeechToText>();
        services.AddScoped<ITextToSpeech, GeminiTextToSpeech>();
        services.AddScoped<ILiveConsul, GeminiLiveConsul>();
    }
}
