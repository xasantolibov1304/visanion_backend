namespace Visanion.Modules.Users.UnitTests.Accounts;

using Visanion.Modules.Users.Application.Accounts.SendVerificationEmail;
using Visanion.Modules.Users.Domain.Accounts;

public class SendVerificationEmailCommandHandlerTests
{
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeIdentityProviderClient _identity = new(new FakeUnitOfWork());
    private readonly FakeCurrentUser _currentUser = new();

    [Fact]
    public async Task Handle_SendsTheEmailToTheSignedInUser()
    {
        _accounts.Add(_currentUser.UserId);

        var result = await Handler().Handle(new SendVerificationEmailCommand(), default);

        Assert.True(result.IsSuccess);
        Assert.Equal([_currentUser.UserId], _identity.VerificationEmails);
    }

    [Fact]
    public async Task Handle_WhenTheEmailIsAlreadyVerified_ReportsIt()
    {
        _accounts.Add(_currentUser.UserId, emailVerified: true);

        var result = await Handler().Handle(new SendVerificationEmailCommand(), default);

        Assert.Equal(AccountErrors.EmailAlreadyVerified, result.Error);
        Assert.Empty(_identity.VerificationEmails);
    }

    [Fact]
    public async Task Handle_WhenOnlyAnotherUserHasAnAccount_ReportsNotFound()
    {
        _accounts.Add(Guid.NewGuid());

        var result = await Handler().Handle(new SendVerificationEmailCommand(), default);

        Assert.Equal(AccountErrors.NotFound, result.Error);
        Assert.Empty(_identity.VerificationEmails);
    }

    private SendVerificationEmailCommandHandler Handler() => new(_identity, _accounts, _currentUser);
}
