namespace Visanion.Modules.Users.Application.Accounts;

internal static class AccountEmails
{
    internal static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
