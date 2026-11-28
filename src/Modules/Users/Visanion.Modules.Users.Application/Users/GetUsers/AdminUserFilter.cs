namespace Visanion.Modules.Users.Application.Users.GetUsers;

public sealed record AdminUserFilter(string? Search = null, string? Role = null)
{
    public static readonly AdminUserFilter None = new();
}
