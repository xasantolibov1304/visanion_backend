using Visanion.Api.Extensions;
using Visanion.Common.Presentation.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimitPolicies(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseRateLimiter();

app.MapHealthChecks("/health").RequireRateLimiting(RateLimitPolicies.Public);

await app.RunAsync();
