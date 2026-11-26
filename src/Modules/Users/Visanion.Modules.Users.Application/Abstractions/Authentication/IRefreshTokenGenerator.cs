namespace Visanion.Modules.Users.Application.Abstractions.Authentication;

public interface IRefreshTokenGenerator
{
    TimeSpan Lifetime { get; }

    RefreshToken Generate();

    string HashOf(string token);
}

public sealed record RefreshToken(string Value, string Hash);
