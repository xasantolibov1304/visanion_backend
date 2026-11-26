namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Users.CreateMyProfile;
using Visanion.Modules.Users.Domain.Users;

public class CreateMyProfileCommandHandlerTests
{
    private static readonly CreateMyProfileCommand Command = new(" Aziz ", "Karimov", "UZ", "uz", "Asia/Tashkent");

    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();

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

    private CreateMyProfileCommandHandler Handler() => new(_unitOfWork, _users, _currentUser, _clock);
}
