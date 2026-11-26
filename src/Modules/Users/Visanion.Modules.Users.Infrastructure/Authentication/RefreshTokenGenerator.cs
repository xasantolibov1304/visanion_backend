namespace Visanion.Modules.Users.Infrastructure.Authentication;

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Visanion.Modules.Users.Application.Abstractions.Authentication;

internal sealed class RefreshTokenGenerator(IOptions<TokenLifetimeOptions> lifetimeOptions) : IRefreshTokenGenerator
{
    private const int TokenBytes = 32;

    public TimeSpan Lifetime => TimeSpan.FromDays(lifetimeOptions.Value.RefreshTokenDays);

    public RefreshToken Generate()
    {
        var value = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(TokenBytes));

        return new RefreshToken(value, HashOf(value));
    }

    public string HashOf(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
