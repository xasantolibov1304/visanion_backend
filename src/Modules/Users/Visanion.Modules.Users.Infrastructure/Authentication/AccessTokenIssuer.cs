namespace Visanion.Modules.Users.Infrastructure.Authentication;

using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Authentication;

internal sealed class AccessTokenIssuer(
    JwtSigningKey signingKey,
    IOptions<AuthenticationOptions> authenticationOptions,
    IOptions<TokenLifetimeOptions> lifetimeOptions) : IAccessTokenIssuer
{
    private static readonly JsonWebTokenHandler Handler = new();

    public AccessToken Issue(Guid userId, IReadOnlyCollection<string> roles, string? timeZone, DateTime utcNow)
    {
        var expiresOnUtc = utcNow.AddMinutes(lifetimeOptions.Value.AccessTokenMinutes);

        List<Claim> claims =
        [
            new(TokenClaims.Subject, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            .. roles.Select(role => new Claim(TokenClaims.Roles, role))
        ];

        if (!string.IsNullOrEmpty(timeZone))
        {
            claims.Add(new Claim(TokenClaims.TimeZone, timeZone));
        }

        var token = Handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = authenticationOptions.Value.Issuer,
            Audience = authenticationOptions.Value.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = utcNow,
            NotBefore = utcNow,
            Expires = expiresOnUtc,
            SigningCredentials = signingKey.Credentials
        });

        return new AccessToken(token, expiresOnUtc);
    }
}
