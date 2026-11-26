namespace Visanion.Modules.Users.UnitTests.UserConsents;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.UserConsents.GrantMyConsent;
using Visanion.Modules.Users.Domain.UserConsents;
using Visanion.Modules.Users.Domain.Users;

public class GrantMyConsentCommandHandlerTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_GrantsTheConsent()
    {
        var user = _users.Add(_currentUser.UserId);

        var result = await Handler().Handle(new GrantMyConsentCommand(ConsentType.AiProcessing, " 2026-01 "), default);

        Assert.True(result.IsSuccess);
        Assert.True(user.HasActiveConsent(ConsentType.AiProcessing));
        Assert.Equal("2026-01", Assert.Single(user.Consents).Version);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenOnlyAnotherUserHasAProfile_ReportsNotFound()
    {
        var other = _users.Add(Guid.NewGuid());

        var result = await Handler().Handle(new GrantMyConsentCommand(ConsentType.AiProcessing, "2026-01"), default);

        Assert.Equal(UserErrors.NotFound, result.Error);
        Assert.Empty(other.Consents);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private GrantMyConsentCommandHandler Handler() => new(_unitOfWork, _users, _currentUser, _clock);
}
