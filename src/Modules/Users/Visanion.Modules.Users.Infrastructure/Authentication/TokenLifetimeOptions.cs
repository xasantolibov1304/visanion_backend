namespace Visanion.Modules.Users.Infrastructure.Authentication;

internal sealed class TokenLifetimeOptions
{
    public int AccessTokenMinutes { get; init; } = 15;

    public int RefreshTokenDays { get; init; } = 30;
}
