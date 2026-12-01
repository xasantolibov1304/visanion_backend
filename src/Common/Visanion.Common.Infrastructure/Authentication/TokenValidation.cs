namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

internal static class TokenValidation
{
    private static readonly TimeSpan ClockSkew = TimeSpan.FromSeconds(30);

    internal static TokenValidationParameters CreateParameters(AuthenticationOptions options) =>
        new()
        {
            ValidIssuer = options.Authority,
            ValidAudience = options.Audience,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ClockSkew = ClockSkew,
            NameClaimType = TokenClaims.Subject,
            RoleClaimType = ClaimTypes.Role
        };
}
