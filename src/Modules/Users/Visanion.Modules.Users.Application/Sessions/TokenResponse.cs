namespace Visanion.Modules.Users.Application.Sessions;

public sealed record TokenResponse(
    string AccessToken,
    DateTime AccessTokenExpiresOnUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresOnUtc);
