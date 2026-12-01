namespace Visanion.Modules.Users.Application.Users;

using Visanion.Common.Application.Authorization;

internal static class ApplicationRoles
{
    internal static string[] Stored(IEnumerable<string> roles) =>
        [.. roles.Where(role => role != Roles.User && Roles.All.Contains(role)).Distinct(StringComparer.Ordinal)];
}
