using System.Reflection;
using System.Text.Json.Serialization;
using Serilog;
using Visanion.Api.Extensions;
using Visanion.Api.Middleware;
using Visanion.Common.Application;
using Visanion.Common.Infrastructure;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Infrastructure.Logging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Audit.Infrastructure;
using Visanion.Modules.Billing.Infrastructure;
using Visanion.Modules.Catalog.Infrastructure;
using Visanion.Modules.Documents.Infrastructure;
using Visanion.Modules.Interviews.Infrastructure;
using Visanion.Modules.Users.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.With<SensitiveQueryRedactionEnricher>());

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

Assembly[] moduleApplicationAssemblies =
[
    Visanion.Modules.Users.Application.AssemblyReference.Assembly,
    Visanion.Modules.Catalog.Application.AssemblyReference.Assembly,
    Visanion.Modules.Interviews.Application.AssemblyReference.Assembly,
    Visanion.Modules.Billing.Application.AssemblyReference.Assembly,
    Visanion.Modules.Documents.Application.AssemblyReference.Assembly,
    Visanion.Modules.Audit.Application.AssemblyReference.Assembly
];

builder.Services.AddApplication(moduleApplicationAssemblies);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddRateLimitPolicies(builder.Configuration);
builder.Services.AddHealthChecksForApi();
builder.Services.AddOpenApiDocumentation();

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddCatalogModule(builder.Configuration);
builder.Services.AddInterviewsModule(builder.Configuration);
builder.Services.AddBillingModule(builder.Configuration);
builder.Services.AddDocumentsModule(builder.Configuration);
builder.Services.AddAuditModule(builder.Configuration);

var app = builder.Build();

await app.ApplyMigrationsAsync();

app.UseExceptionHandler();
app.MapOpenApiDocumentation();
app.UseSerilogRequestLogging();
app.UseWebSockets(new WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(30) });
app.UseCors(CorsExtensions.FrontendPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapHealthEndpoints();
app.MapBackgroundJobsDashboard();
app.MapEndpoints();

await app.RunAsync();
