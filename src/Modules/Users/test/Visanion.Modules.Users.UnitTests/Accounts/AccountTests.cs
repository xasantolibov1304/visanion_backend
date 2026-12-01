namespace Visanion.Modules.Users.UnitTests.Accounts;

using Visanion.Modules.Users.Domain.Accounts;

public class AccountTests
{
    private static readonly DateTime CreatedOnUtc = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Synchronize_WhenTheEmailIsVerified_RecordsTheChange()
    {
        var account = Account.Create(Guid.NewGuid(), "aziz@example.com", emailVerified: false, CreatedOnUtc);
        var utcNow = CreatedOnUtc.AddDays(1);

        account.Synchronize("aziz@example.com", emailVerified: true, utcNow);

        Assert.True(account.EmailVerified);
        Assert.Equal(utcNow, account.UpdatedOnUtc);
    }

    [Fact]
    public void Synchronize_WhenNothingChanged_KeepsTheUpdateTime()
    {
        var account = Account.Create(Guid.NewGuid(), "aziz@example.com", emailVerified: true, CreatedOnUtc);

        account.Synchronize("aziz@example.com", emailVerified: true, CreatedOnUtc.AddDays(1));

        Assert.Equal(CreatedOnUtc, account.UpdatedOnUtc);
    }
}
