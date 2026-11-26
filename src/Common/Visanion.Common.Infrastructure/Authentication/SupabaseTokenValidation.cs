namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

internal static class SupabaseTokenValidation
{
    private const string JwksPath = "/.well-known/jwks.json";

    private static readonly TimeSpan ClockSkew = TimeSpan.FromSeconds(30);

    internal static TokenValidationParameters CreateParameters(SupabaseAuthenticationOptions options) =>
        new()
        {
            ValidIssuer = options.Issuer,
            ValidAudience = options.Audience,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidAlgorithms = [SecurityAlgorithms.EcdsaSha256, SecurityAlgorithms.RsaSha256],
            ClockSkew = ClockSkew,
            NameClaimType = SupabaseClaims.Subject,
            RoleClaimType = ClaimTypes.Role
        };

    internal static string JwksAddress(string issuer) => issuer.TrimEnd('/') + JwksPath;
}
