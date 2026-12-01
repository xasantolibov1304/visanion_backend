namespace Visanion.Modules.Users.UnitTests.Accounts;

using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Accounts.ForgotPassword;
using Visanion.Modules.Users.Domain.Accounts;

public class ForgotPasswordCommandHandlerTests
{
    private readonly FakeIdentityProviderClient _identity = new(new FakeUnitOfWork());

    [Fact]
    public async Task Handle_AsksKeycloakToSendTheResetEmailToTheNormalizedAddress()
    {
        var result = await Handler().Handle(new ForgotPasswordCommand(" Aziz@Example.com "), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(["aziz@example.com"], _identity.PasswordResetEmails);
    }

    [Fact]
    public async Task Handle_WhenSendingFails_StillSucceedsSoTheEmailCannotBeProbed()
    {
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(new ForgotPasswordCommand("aziz@example.com"), default);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validator_RejectsInvalidEmail(string email) =>
        Assert.False(new ForgotPasswordCommandValidator().Validate(new ForgotPasswordCommand(email)).IsValid);

    private ForgotPasswordCommandHandler Handler() => new(_identity);
}
