namespace Visanion.Modules.Users.Presentation.Sessions.Requests;

internal sealed record RefreshTokenRequest
{
    public string RefreshToken { get; init; } = string.Empty;
}
