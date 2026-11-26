namespace Visanion.Modules.Users.Presentation.UserConsents.Requests;

using Visanion.Modules.Users.Domain.UserConsents;

internal sealed record GrantMyConsentRequest
{
    public ConsentType Type { get; init; }
    public string Version { get; init; } = string.Empty;
}
