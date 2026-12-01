namespace Visanion.Modules.Users.Application.Sessions;

using Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record TokenResponse(
    string AccessToken,
    DateTime AccessTokenExpiresOnUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresOnUtc)
{
    internal static TokenResponse From(IdentityTokens tokens) =>
        new(tokens.AccessToken, tokens.AccessTokenExpiresOnUtc, tokens.RefreshToken, tokens.RefreshTokenExpiresOnUtc);
}
