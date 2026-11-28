namespace Visanion.Modules.Users.Presentation.Users.Requests;

internal sealed record SetUserRoleRequest
{
    public string Role { get; init; } = string.Empty;
}
