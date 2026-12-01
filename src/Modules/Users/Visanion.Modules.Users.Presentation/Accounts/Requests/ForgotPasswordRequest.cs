namespace Visanion.Modules.Users.Presentation.Accounts.Requests;

internal sealed record ForgotPasswordRequest
{
    public string Email { get; init; } = string.Empty;
}
