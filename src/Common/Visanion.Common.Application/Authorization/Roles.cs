namespace Visanion.Common.Application.Authorization;

public static class Roles
{
    public const string User = "user";
    public const string Admin = "admin";

    public static readonly IReadOnlyCollection<string> All = [User, Admin];
}
