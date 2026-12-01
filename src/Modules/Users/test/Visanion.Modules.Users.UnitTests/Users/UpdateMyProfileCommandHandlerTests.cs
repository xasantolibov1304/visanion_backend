namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Users.UpdateMyProfile;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.Users;

public class UpdateMyProfileCommandHandlerTests
{
    private static readonly UpdateMyProfileCommand Command = new("Dilnoza", " Rahimova ", "KZ", "ru", "Asia/Almaty");

    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();
    private readonly FakeIdentityProviderClient _identity;

    public UpdateMyProfileCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
    }

    [Fact]
    public async Task Handle_UpdatesTheSignedInUsersProfile()
    {
        var user = _users.Add(_currentUser.UserId);

        var result = await Handler().Handle(Command, default);

        Assert.True(result.IsSuccess);
        Assert.Equal("Rahimova", user.LastName);
        Assert.Equal("ru", user.PreferredLocale);
        Assert.Equal(_clock.UtcNow, user.UpdatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenOnlyAnotherUserHasAProfile_ReportsNotFound()
    {
        var other = _users.Add(Guid.NewGuid());

        var result = await Handler().Handle(Command, default);

        Assert.Equal(UserErrors.NotFound, result.Error);
        Assert.Equal("Aziz", other.FirstName);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_CopiesTheNewTimeZoneToKeycloakBeforeSaving()
    {
        _users.Add(_currentUser.UserId);

        await Handler().Handle(Command, default);

        var profile = _identity.Profiles[_currentUser.UserId];
        Assert.Equal("Asia/Almaty", profile.TimeZone);
        Assert.Equal("Rahimova", profile.LastName);
        Assert.Equal(0, _identity.SaveCountAtFirstChange);
    }

    [Fact]
    public async Task Handle_WhenKeycloakFails_SavesNothing()
    {
        _users.Add(_currentUser.UserId);
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(AccountErrors.IdentityUnavailable, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private UpdateMyProfileCommandHandler Handler() => new(_unitOfWork, _users, _identity, _currentUser, _clock);
}
