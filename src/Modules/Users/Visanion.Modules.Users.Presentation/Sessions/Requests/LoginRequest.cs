namespace Visanion.Modules.Users.Presentation.Sessions.Requests;

internal sealed record LoginRequest
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
