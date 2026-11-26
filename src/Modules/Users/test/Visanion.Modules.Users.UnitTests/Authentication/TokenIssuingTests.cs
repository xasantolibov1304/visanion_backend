namespace Visanion.Modules.Users.UnitTests.Authentication;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Infrastructure.Authentication;

public class TokenIssuingTests
{
    private static readonly AuthenticationOptions AuthenticationOptions = new() { Issuer = "visanion", Audience = "visanion" };
    private static readonly TokenLifetimeOptions Lifetimes = new() { AccessTokenMinutes = 15, RefreshTokenDays = 30 };

    private readonly JwtSigningKey _signingKey = JwtSigningKey.FromPem(TestSigningKeys.CreatePem());

    [Fact]
    public async Task AccessToken_IsSignedAndCarriesTheUserRolesAndTimeZone()
    {
        var userId = Guid.NewGuid();
        var utcNow = DateTime.UtcNow;

        var token = Issuer().Issue(userId, ["admin"], "Asia/Tashkent", utcNow);

        var result = await new JsonWebTokenHandler { MapInboundClaims = false }.ValidateTokenAsync(token.Value, new TokenValidationParameters
        {
            ValidIssuer = "visanion",
            ValidAudience = "visanion",
            IssuerSigningKey = _signingKey.Key,
            ValidAlgorithms = [SecurityAlgorithms.EcdsaSha256]
        });

        Assert.True(result.IsValid);
        Assert.Equal(userId.ToString(), result.ClaimsIdentity.FindFirst("sub")?.Value);
        Assert.Equal("admin", result.ClaimsIdentity.FindFirst("app_roles")?.Value);
        Assert.Equal("Asia/Tashkent", result.ClaimsIdentity.FindFirst("time_zone")?.Value);
        Assert.Equal(utcNow.AddMinutes(15), token.ExpiresOnUtc);
    }

    [Fact]
    public void RefreshToken_IsRandomAndHashedDeterministically()
    {
        var generator = new RefreshTokenGenerator(Options.Create(Lifetimes));

        var first = generator.Generate();
        var second = generator.Generate();

        Assert.NotEqual(first.Value, second.Value);
        Assert.Equal(first.Hash, generator.HashOf(first.Value));
        Assert.Equal(64, first.Hash.Length);
        Assert.DoesNotContain(first.Value, first.Hash, StringComparison.Ordinal);
        Assert.Equal(TimeSpan.FromDays(30), generator.Lifetime);
    }

    private AccessTokenIssuer Issuer() =>
        new(_signingKey, Options.Create(AuthenticationOptions), Options.Create(Lifetimes));
}
