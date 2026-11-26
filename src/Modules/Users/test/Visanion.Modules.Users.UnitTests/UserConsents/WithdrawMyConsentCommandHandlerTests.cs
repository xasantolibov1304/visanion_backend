namespace Visanion.Modules.Users.UnitTests.UserConsents;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.UserConsents.WithdrawMyConsent;
using Visanion.Modules.Users.Domain.UserConsents;
using Visanion.Modules.Users.Domain.Users;

public class WithdrawMyConsentCommandHandlerTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_WithdrawsTheConsent()
    {
        var user = _users.Add(_currentUser.UserId);
        user.GrantConsent(ConsentType.AiProcessing, "2026-01", _clock.UtcNow.AddDays(-1));

        var result = await Handler().Handle(new WithdrawMyConsentCommand(ConsentType.AiProcessing), default);

        Assert.True(result.IsSuccess);
        Assert.False(user.HasActiveConsent(ConsentType.AiProcessing));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenOnlyAnotherUserHasAProfile_ReportsNotFound()
    {
        var other = _users.Add(Guid.NewGuid());
        other.GrantConsent(ConsentType.AiProcessing, "2026-01", _clock.UtcNow);

        var result = await Handler().Handle(new WithdrawMyConsentCommand(ConsentType.AiProcessing), default);

        Assert.Equal(UserErrors.NotFound, result.Error);
        Assert.True(other.HasActiveConsent(ConsentType.AiProcessing));
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private WithdrawMyConsentCommandHandler Handler() => new(_unitOfWork, _users, _currentUser, _clock);
}
