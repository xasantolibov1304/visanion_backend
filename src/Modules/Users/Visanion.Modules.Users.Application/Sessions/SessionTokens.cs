namespace Visanion.Modules.Users.Application.Sessions;

using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Domain.Sessions;
using Visanion.Modules.Users.Domain.Users;

internal static class SessionTokens
{
    internal static TokenResponse Create(
        IAccessTokenIssuer accessTokenIssuer,
        Session session,
        User? profile,
        string refreshToken,
        DateTime utcNow)
    {
        string[] roles = profile is null ? [] : [.. profile.Roles.Select(role => role.Role)];

        var accessToken = accessTokenIssuer.Issue(session.UserId, roles, profile?.TimeZone, utcNow);

        return new TokenResponse(accessToken.Value, accessToken.ExpiresOnUtc, refreshToken, session.ExpiresOnUtc);
    }
}
