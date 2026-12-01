namespace Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record IdentityTokens(
    Guid UserId,
    string Email,
    bool EmailVerified,
    IReadOnlyCollection<string> Roles,
    string AccessToken,
    DateTime AccessTokenExpiresOnUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresOnUtc);
