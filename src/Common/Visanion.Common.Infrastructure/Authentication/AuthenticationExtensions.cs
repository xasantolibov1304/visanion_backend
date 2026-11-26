namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Visanion.Common.Application.Authorization;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddAuthenticationAndAuthorization(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = configuration.GetSection(SupabaseAuthenticationOptions.SectionName)
            .Get<SupabaseAuthenticationOptions>();

        if (options is null || string.IsNullOrWhiteSpace(options.Issuer) || string.IsNullOrWhiteSpace(options.Audience))
        {
            throw new InvalidOperationException("Authentication:Issuer and Authentication:Audience must be configured");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(jwt => ConfigureJwtBearer(jwt, options));

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.User, policy => policy.RequireRole(Roles.User, Roles.Admin))
            .AddPolicy(Policies.Admin, policy => policy.RequireRole(Roles.Admin));

        return services;
    }

    private static void ConfigureJwtBearer(JwtBearerOptions jwt, SupabaseAuthenticationOptions options)
    {
        jwt.MapInboundClaims = false;
        jwt.RequireHttpsMetadata = options.RequireHttpsMetadata;
        jwt.TokenValidationParameters = SupabaseTokenValidation.CreateParameters(options);
        jwt.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            SupabaseTokenValidation.JwksAddress(options.Issuer),
            new JwksConfigurationRetriever(),
            new HttpDocumentRetriever { RequireHttps = options.RequireHttpsMetadata });

        jwt.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                if (context.Principal?.Identity is ClaimsIdentity identity)
                {
                    SupabaseRoleMapper.AddApplicationRoles(identity);
                }

                return Task.CompletedTask;
            }
        };
    }
}
