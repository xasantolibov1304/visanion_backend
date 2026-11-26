namespace Visanion.Modules.Users.Domain.UserRoles;

public sealed class UserRole
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}
