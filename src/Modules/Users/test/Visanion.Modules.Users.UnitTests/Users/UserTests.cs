namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Modules.Users.Domain.UserConsents;
using Visanion.Modules.Users.Domain.Users;

public class UserTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);

    private readonly User _user = User.Create(Guid.NewGuid(), "Aziz", "Karimov", "UZ", "uz", "Asia/Tashkent", Now);

    [Fact]
    public void GrantConsent_MakesTheConsentActive()
    {
        _user.GrantConsent(ConsentType.AiProcessing, "2026-01", Now);

        Assert.True(_user.HasActiveConsent(ConsentType.AiProcessing));
        Assert.Equal(_user.Id, Assert.Single(_user.Consents).UserId);
    }

    [Fact]
    public void GrantConsent_WhenTheSameVersionIsActive_DoesNothing()
    {
        _user.GrantConsent(ConsentType.AiProcessing, "2026-01", Now);

        _user.GrantConsent(ConsentType.AiProcessing, "2026-01", Now.AddDays(1));

        Assert.Single(_user.Consents);
    }

    [Fact]
    public void GrantConsent_WhenANewVersionIsGranted_WithdrawsThePreviousOne()
    {
        _user.GrantConsent(ConsentType.AiProcessing, "2026-01", Now);

        _user.GrantConsent(ConsentType.AiProcessing, "2026-06", Now.AddDays(1));

        var previous = _user.Consents.Single(consent => consent.Version == "2026-01");
        var current = _user.Consents.Single(consent => consent.Version == "2026-06");
        Assert.Equal(Now.AddDays(1), previous.WithdrawnOnUtc);
        Assert.True(current.IsActive);
    }

    [Fact]
    public void WithdrawConsent_EndsTheActiveConsentAndKeepsItsHistory()
    {
        _user.GrantConsent(ConsentType.AiProcessing, "2026-01", Now);

        _user.WithdrawConsent(ConsentType.AiProcessing, Now.AddHours(1));

        Assert.False(_user.HasActiveConsent(ConsentType.AiProcessing));
        Assert.Equal(Now.AddHours(1), Assert.Single(_user.Consents).WithdrawnOnUtc);
    }

    [Fact]
    public void WithdrawConsent_WhenNothingIsActive_DoesNothing()
    {
        _user.WithdrawConsent(ConsentType.AiProcessing, Now);

        Assert.Empty(_user.Consents);
    }

    [Fact]
    public void UpdateProfile_ChangesTheProfileAndTheUpdateTime()
    {
        _user.UpdateProfile("Dilnoza", "Rahimova", "KZ", "ru", "Asia/Almaty", Now.AddDays(2));

        Assert.Equal("Dilnoza", _user.FirstName);
        Assert.Equal("KZ", _user.CountryCode);
        Assert.Equal(Now, _user.CreatedOnUtc);
        Assert.Equal(Now.AddDays(2), _user.UpdatedOnUtc);
    }
}
