namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Tests.Fakes;

public class TokenValidationTests
{
    private const string Issuer = "visanion";
    private const string Audience = "visanion";

    private static readonly AuthenticationOptions Options = new() { Issuer = Issuer, Audience = Audience };

    private readonly JwtSigningKey _signingKey = JwtSigningKey.FromPem(TestSigningKeys.CreatePem());
    private readonly JsonWebTokenHandler _handler = new() { MapInboundClaims = false };

    [Fact]
    public async Task Validate_WhenSignedByTheApiKey_Succeeds()
    {
        var result = await ValidateAsync(CreateToken(_signingKey.Credentials));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenAudienceIsWrong_Fails() =>
        Assert.False((await ValidateAsync(CreateToken(_signingKey.Credentials, audience: "other"))).IsValid);

    [Fact]
    public async Task Validate_WhenIssuerIsWrong_Fails() =>
        Assert.False((await ValidateAsync(CreateToken(_signingKey.Credentials, issuer: "other"))).IsValid);

    [Fact]
    public async Task Validate_WhenExpired_Fails() =>
        Assert.False((await ValidateAsync(CreateToken(_signingKey.Credentials, expiresIn: TimeSpan.FromMinutes(-5)))).IsValid);

    [Fact]
    public async Task Validate_WhenSignedWithASharedSecret_Fails()
    {
        var secret = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(new string('s', 64)));

        var result = await ValidateAsync(CreateToken(new SigningCredentials(secret, SecurityAlgorithms.HmacSha256)));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenSignedByAnotherKey_Fails()
    {
        var otherKey = JwtSigningKey.FromPem(TestSigningKeys.CreatePem());

        var result = await ValidateAsync(CreateToken(otherKey.Credentials));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void FromPem_WhenNotAKey_Throws() =>
        Assert.Throws<InvalidOperationException>(() => JwtSigningKey.FromPem("not a key"));

    [Fact]
    public void FromPem_WhenNotP256_Throws()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP384);

        Assert.Throws<InvalidOperationException>(() => JwtSigningKey.FromPem(key.ExportPkcs8PrivateKeyPem()));
    }

    private Task<TokenValidationResult> ValidateAsync(string token) =>
        _handler.ValidateTokenAsync(token, TokenValidation.CreateParameters(Options, _signingKey));

    private string CreateToken(
        SigningCredentials credentials,
        string issuer = Issuer,
        string audience = Audience,
        TimeSpan? expiresIn = null)
    {
        var expires = DateTime.UtcNow + (expiresIn ?? TimeSpan.FromMinutes(15));

        return _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            IssuedAt = expires.AddMinutes(-15),
            NotBefore = expires.AddMinutes(-15),
            Expires = expires,
            Subject = new ClaimsIdentity([new Claim("sub", Guid.NewGuid().ToString())]),
            SigningCredentials = credentials
        });
    }
}
