namespace Visanion.Modules.Users.UnitTests.Accounts;

using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.Application.Accounts.Register;

public class RegisterCommandHandlerTests
{
    private readonly FakeIdentityProvider _identity = new();

    [Fact]
    public async Task Handle_RegistersTheTrimmedEmail()
    {
        var result = await new RegisterCommandHandler(_identity).Handle(new RegisterCommand(" aziz@example.com ", "long-password"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal("aziz@example.com", _identity.RegisteredEmail);
    }

    [Fact]
    public async Task Handle_WhenTheEmailIsTaken_ReportsIt()
    {
        _identity.RegisterResult = Visanion.Common.Domain.Result.Failure<Guid>(AccountErrors.EmailTaken);

        var result = await new RegisterCommandHandler(_identity).Handle(new RegisterCommand("aziz@example.com", "long-password"), default);

        Assert.Equal(AccountErrors.EmailTaken, result.Error);
    }

    [Theory]
    [InlineData("not-an-email", "long-password")]
    [InlineData("aziz@example.com", "short")]
    public void Validator_RejectsInvalidInput(string email, string password) =>
        Assert.False(new RegisterCommandValidator().Validate(new RegisterCommand(email, password)).IsValid);
}
