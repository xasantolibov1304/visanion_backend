namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Visanion.Common.Infrastructure.Authentication;

public class TokenValidationTests
{
    private const string Issuer = "http://localhost:8080/realms/visanion";
    private const string Audience = "visanion-api";

    private static readonly AuthenticationOptions Options = new() { Authority = Issuer, Audience = Audience };

    private readonly RsaSecurityKey _realmKey = new(RSA.Create(2048)) { KeyId = "realm" };
    private readonly JsonWebTokenHandler _handler = new() { MapInboundClaims = false };

    [Fact]
    public async Task Validate_WhenSignedByTheRealmKey_Succeeds()
    {
        var result = await ValidateAsync(CreateToken(RealmCredentials()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenAudienceIsWrong_Fails() =>
        Assert.False((await ValidateAsync(CreateToken(RealmCredentials(), audience: "account"))).IsValid);

    [Fact]
    public async Task Validate_WhenIssuerIsWrong_Fails() =>
        Assert.False((await ValidateAsync(CreateToken(RealmCredentials(), issuer: "http://localhost:8080/realms/other"))).IsValid);

    [Fact]
    public async Task Validate_WhenExpired_Fails() =>
        Assert.False((await ValidateAsync(CreateToken(RealmCredentials(), expiresIn: TimeSpan.FromMinutes(-5)))).IsValid);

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
        var otherKey = new RsaSecurityKey(RSA.Create(2048)) { KeyId = "realm" };

        var result = await ValidateAsync(CreateToken(new SigningCredentials(otherKey, SecurityAlgorithms.RsaSha256)));

        Assert.False(result.IsValid);
    }

    private SigningCredentials RealmCredentials() => new(_realmKey, SecurityAlgorithms.RsaSha256);

    private Task<TokenValidationResult> ValidateAsync(string token)
    {
        var parameters = TokenValidation.CreateParameters(Options);
        parameters.IssuerSigningKey = _realmKey;

        return _handler.ValidateTokenAsync(token, parameters);
    }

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
