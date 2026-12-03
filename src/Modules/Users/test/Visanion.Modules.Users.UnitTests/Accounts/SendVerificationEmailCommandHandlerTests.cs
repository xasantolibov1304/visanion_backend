namespace Visanion.Modules.Users.UnitTests.Accounts;

using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Accounts.SendVerificationEmail;
using Visanion.Modules.Users.Domain.Accounts;

public class SendVerificationEmailCommandHandlerTests
{
    private readonly FakeIdentityProviderClient _identity = new(new FakeUnitOfWork());

    [Fact]
    public async Task Handle_AsksKeycloakToResendTheEmailToTheNormalizedAddress()
    {
        var result = await Handler().Handle(new SendVerificationEmailCommand(" Aziz@Example.com "), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(["aziz@example.com"], _identity.ResentVerificationEmails);
    }

    [Fact]
    public async Task Handle_WhenSendingFails_StillSucceedsSoTheEmailCannotBeProbed()
    {
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(new SendVerificationEmailCommand("aziz@example.com"), default);

        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validator_RejectsInvalidEmail(string email) =>
        Assert.False(new SendVerificationEmailCommandValidator().Validate(new SendVerificationEmailCommand(email)).IsValid);

    private SendVerificationEmailCommandHandler Handler() => new(_identity);
}
