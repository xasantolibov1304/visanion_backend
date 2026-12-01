namespace Visanion.Modules.Users.Application.Accounts;

public static class AccountLimits
{
    public const int EmailMaxLength = 256;
    public const int PasswordMinLength = 10;
    public const int PasswordMaxLength = 128;
    public const int RefreshTokenMaxLength = 4096;
}
