namespace Visanion.Modules.Users.Presentation.Accounts.Requests;

internal sealed record SendVerificationEmailRequest
{
    public string Email { get; init; } = string.Empty;
}
