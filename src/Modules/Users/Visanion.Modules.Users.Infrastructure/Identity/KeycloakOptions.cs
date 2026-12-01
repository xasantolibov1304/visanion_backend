namespace Visanion.Modules.Users.Infrastructure.Identity;

internal sealed class KeycloakOptions
{
    public const string SectionName = "Identity:Keycloak";

    public string BaseUrl { get; init; } = string.Empty;

    public string Realm { get; init; } = string.Empty;

    public string ClientId { get; init; } = string.Empty;

    public string ClientSecret { get; init; } = string.Empty;

    public string? EmailRedirectUrl { get; init; }

    public int TimeoutSeconds { get; init; } = 10;

    public int PasswordResetLinkMinutes { get; init; } = 60;
}
