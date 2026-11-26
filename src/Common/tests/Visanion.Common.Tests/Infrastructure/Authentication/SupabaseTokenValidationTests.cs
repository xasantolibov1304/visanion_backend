namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;
using Visanion.Common.Infrastructure.Authentication;

public sealed class SupabaseTokenValidationTests : IDisposable
{
    private const string Issuer = "https://project.supabase.co/auth/v1";
    private const string Audience = "authenticated";
    private const string KeyId = "supabase-key";

    private readonly ECDsa _signingKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    private readonly JsonWebTokenHandler _handler = new() { MapInboundClaims = false };

    [Fact]
    public async Task Validate_WhenTokenIsSignedByTheProjectKey_Succeeds()
    {
        var result = await ValidateAsync(CreateToken(EcdsaCredentials()));

        Assert.True(result.IsValid);
        Assert.Equal("authenticated", result.ClaimsIdentity.FindFirst("role")?.Value);
    }

    [Fact]
    public async Task Validate_WhenAudienceIsWrong_Fails()
    {
        var result = await ValidateAsync(CreateToken(EcdsaCredentials(), audience: "anon"));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenIssuerIsWrong_Fails()
    {
        var result = await ValidateAsync(CreateToken(EcdsaCredentials(), issuer: "https://other.supabase.co/auth/v1"));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenExpired_Fails()
    {
        var result = await ValidateAsync(CreateToken(EcdsaCredentials(), expiresIn: TimeSpan.FromMinutes(-5)));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenSignedWithASharedSecret_Fails()
    {
        var secret = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(new string('s', 64))) { KeyId = KeyId };

        var result = await ValidateAsync(CreateToken(new SigningCredentials(secret, SecurityAlgorithms.HmacSha256)));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenSignedByAnotherKey_Fails()
    {
        using var otherKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var credentials = new SigningCredentials(
            new ECDsaSecurityKey(otherKey) { KeyId = KeyId },
            SecurityAlgorithms.EcdsaSha256);

        var result = await ValidateAsync(CreateToken(credentials));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void JwksAddress_IsUnderTheIssuer() =>
        Assert.Equal(
            "https://project.supabase.co/auth/v1/.well-known/jwks.json",
            SupabaseTokenValidation.JwksAddress(Issuer + "/"));

    public void Dispose() => _signingKey.Dispose();

    private async Task<TokenValidationResult> ValidateAsync(string token)
    {
        var configuration = await new JwksConfigurationRetriever().GetConfigurationAsync(
            SupabaseTokenValidation.JwksAddress(Issuer),
            new StaticDocumentRetriever(JwksDocument()),
            CancellationToken.None);

        var parameters = SupabaseTokenValidation.CreateParameters(
            new SupabaseAuthenticationOptions { Issuer = Issuer, Audience = Audience });
        parameters.IssuerSigningKeys = configuration.SigningKeys;

        return await _handler.ValidateTokenAsync(token, parameters);
    }

    private string CreateToken(
        SigningCredentials credentials,
        string issuer = Issuer,
        string audience = Audience,
        TimeSpan? expiresIn = null)
    {
        var now = DateTime.UtcNow;
        var expires = now + (expiresIn ?? TimeSpan.FromHours(1));

        return _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            IssuedAt = expires.AddHours(-1),
            NotBefore = expires.AddHours(-1),
            Expires = expires,
            Subject = new ClaimsIdentity([new Claim("sub", Guid.NewGuid().ToString()), new Claim("role", "authenticated")]),
            SigningCredentials = credentials
        });
    }

    private SigningCredentials EcdsaCredentials() =>
        new(new ECDsaSecurityKey(_signingKey) { KeyId = KeyId }, SecurityAlgorithms.EcdsaSha256);

    private string JwksDocument()
    {
        var parameters = _signingKey.ExportParameters(includePrivateParameters: false);

        return $$"""
            {"keys":[{"kty":"EC","crv":"P-256","alg":"ES256","use":"sig","kid":"{{KeyId}}","x":"{{Base64UrlEncoder.Encode(parameters.Q.X)}}","y":"{{Base64UrlEncoder.Encode(parameters.Q.Y)}}"}]}
            """;
    }

    private sealed class StaticDocumentRetriever(string document) : IDocumentRetriever
    {
        public Task<string> GetDocumentAsync(string address, CancellationToken cancel) => Task.FromResult(document);
    }
}
