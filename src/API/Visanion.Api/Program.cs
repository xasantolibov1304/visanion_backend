using System.Reflection;
using System.Text.Json.Serialization;
using Serilog;
using Visanion.Api.Extensions;
using Visanion.Api.Middleware;
using Visanion.Common.Application;
using Visanion.Common.Infrastructure;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Presentation.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

Assembly[] moduleApplicationAssemblies = [];

builder.Services.AddApplication(moduleApplicationAssemblies);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);
builder.Services.AddRateLimitPolicies(builder.Configuration);
builder.Services.AddHealthChecksForApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapHealthEndpoints();
app.MapBackgroundJobsDashboard();
app.MapEndpoints();

await app.RunAsync();
