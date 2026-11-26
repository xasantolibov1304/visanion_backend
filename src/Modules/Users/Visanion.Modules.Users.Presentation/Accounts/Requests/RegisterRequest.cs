namespace Visanion.Modules.Users.Presentation.Accounts.Requests;

internal sealed record RegisterRequest
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
