namespace Visanion.Modules.Users.Application.Abstractions.Authentication;

public interface IAccessTokenIssuer
{
    AccessToken Issue(Guid userId, IReadOnlyCollection<string> roles, string? timeZone, DateTime utcNow);
}

public sealed record AccessToken(string Value, DateTime ExpiresOnUtc);
