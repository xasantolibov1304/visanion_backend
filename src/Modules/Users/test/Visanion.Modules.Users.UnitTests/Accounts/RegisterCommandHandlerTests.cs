namespace Visanion.Modules.Users.UnitTests.Accounts;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Accounts.Register;
using Visanion.Modules.Users.Domain.Accounts;

public class RegisterCommandHandlerTests
{
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeIdentityProviderClient _identity;
    private readonly FakeClock _clock = new();

    public RegisterCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
    }

    [Fact]
    public async Task Handle_CreatesTheAccountWithTheNormalizedEmail()
    {
        var result = await Handler().Handle(new RegisterCommand(" Aziz@Example.com ", "long-password"), default);

        Assert.Equal(_identity.NextAccountId, result.Data);
        Assert.Equal("aziz@example.com", _identity.CreatedEmail);
        var account = Assert.Single(_accounts.Accounts);
        Assert.Equal(_identity.NextAccountId, account.Id);
        Assert.Equal("aziz@example.com", account.Email);
        Assert.False(account.EmailVerified);
        Assert.Equal(_clock.UtcNow, account.CreatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_SendsTheVerificationEmail()
    {
        await Handler().Handle(new RegisterCommand("aziz@example.com", "long-password"), default);

        Assert.Equal([_identity.NextAccountId], _identity.VerificationEmails);
    }

    [Fact]
    public async Task Handle_WhenTheVerificationEmailFails_StillRegisters()
    {
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(new RegisterCommand("aziz@example.com", "long-password"), default);

        Assert.True(result.IsSuccess);
        Assert.Single(_accounts.Accounts);
    }

    [Fact]
    public async Task Handle_WhenAStaleLocalAccountHasTheEmail_LetsKeycloakDecide()
    {
        _accounts.Add(Guid.NewGuid(), "aziz@example.com");

        var result = await Handler().Handle(new RegisterCommand("aziz@example.com", "long-password"), default);

        Assert.Equal(_identity.NextAccountId, result.Data);
        Assert.Equal(2, _accounts.Accounts.Count);
    }

    [Fact]
    public async Task Handle_WhenKeycloakRefuses_SavesNothing()
    {
        _identity.CreateFailure = Result.Failure<Guid>(AccountErrors.EmailTaken);

        var result = await Handler().Handle(new RegisterCommand("aziz@example.com", "long-password"), default);

        Assert.Equal(AccountErrors.EmailTaken, result.Error);
        Assert.Empty(_accounts.Accounts);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Theory]
    [InlineData("not-an-email", "long-password")]
    [InlineData("aziz@example.com", "short")]
    public void Validator_RejectsInvalidInput(string email, string password) =>
        Assert.False(new RegisterCommandValidator().Validate(new RegisterCommand(email, password)).IsValid);

    private RegisterCommandHandler Handler() => new(_unitOfWork, _identity, _accounts, _clock);
}
