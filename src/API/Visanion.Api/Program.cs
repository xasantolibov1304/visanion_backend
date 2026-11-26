using System.Reflection;
using System.Text.Json.Serialization;
using Serilog;
using Visanion.Api.Extensions;
using Visanion.Api.Middleware;
using Visanion.Common.Application;
using Visanion.Common.Infrastructure;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

Assembly[] moduleApplicationAssemblies = [];

builder.Services.AddApplication(moduleApplicationAssemblies);
builder.Services.AddInfrastructure();
builder.Services.AddRateLimitPolicies(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseRateLimiter();

app.MapHealthChecks("/health").RequireRateLimiting(RateLimitPolicies.Public);
app.MapEndpoints();

await app.RunAsync();
