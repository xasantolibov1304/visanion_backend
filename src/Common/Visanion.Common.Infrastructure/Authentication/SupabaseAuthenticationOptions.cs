namespace Visanion.Common.Infrastructure.Authentication;

internal sealed class SupabaseAuthenticationOptions
{
    internal const string SectionName = "Authentication";

    public string Issuer { get; init; } = string.Empty;

    public string Audience { get; init; } = string.Empty;

    public bool RequireHttpsMetadata { get; init; } = true;
}
