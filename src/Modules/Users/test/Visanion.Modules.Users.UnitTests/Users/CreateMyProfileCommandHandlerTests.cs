namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Users.CreateMyProfile;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.Users;

public class CreateMyProfileCommandHandlerTests
{
    private static readonly CreateMyProfileCommand Command = new(" Aziz ", "Karimov", "UZ", "uz", "Asia/Tashkent");

    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();
    private readonly FakeIdentityProviderClient _identity;

    public CreateMyProfileCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
    }

    [Fact]
    public async Task Handle_CreatesTheProfileForTheSignedInUser()
    {
        var result = await Handler().Handle(Command, default);

        var user = Assert.Single(_users.Inserted);
        Assert.Equal(_currentUser.UserId, result.Data);
        Assert.Equal(_currentUser.UserId, user.Id);
        Assert.Equal("Aziz", user.FirstName);
        Assert.Equal(_clock.UtcNow, user.CreatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheProfileExists_ReportsAlreadyRegistered()
    {
        _users.Add(_currentUser.UserId);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(UserErrors.AlreadyRegistered, result.Error);
        Assert.Empty(_users.Inserted);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserHasAProfile_CreatesOneForTheSignedInUser()
    {
        _users.Add(Guid.NewGuid());

        var result = await Handler().Handle(Command, default);

        Assert.True(result.IsSuccess);
        Assert.Equal(_currentUser.UserId, Assert.Single(_users.Inserted).Id);
    }

    [Fact]
    public async Task Handle_CopiesTheProfileToKeycloakBeforeSaving()
    {
        await Handler().Handle(Command, default);

        var profile = _identity.Profiles[_currentUser.UserId];
        Assert.Equal("Aziz", profile.FirstName);
        Assert.Equal("Asia/Tashkent", profile.TimeZone);
        Assert.Equal("uz", profile.Locale);
        Assert.Equal(0, _identity.SaveCountAtFirstChange);
    }

    [Fact]
    public async Task Handle_WhenKeycloakFails_CreatesNothing()
    {
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(AccountErrors.IdentityUnavailable, result.Error);
        Assert.Empty(_users.Inserted);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private CreateMyProfileCommandHandler Handler() => new(_unitOfWork, _users, _identity, _currentUser, _clock);
}
