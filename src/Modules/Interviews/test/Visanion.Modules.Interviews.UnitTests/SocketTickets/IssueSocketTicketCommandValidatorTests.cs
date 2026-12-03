namespace Visanion.Modules.Interviews.UnitTests.SocketTickets;

using Visanion.Modules.Interviews.Application.SocketTickets.IssueSocketTicket;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public class IssueSocketTicketCommandValidatorTests
{
    private const SocketTicketPurpose UnknownPurpose = (SocketTicketPurpose)99;

    private readonly IssueSocketTicketCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenThePurposeIsUnknown_ReportsUnknownPurpose()
    {
        var result = _validator.Validate(new IssueSocketTicketCommand(Guid.NewGuid(), UnknownPurpose));

        var error = Assert.Single(result.Errors);
        Assert.Equal(SocketTicketErrors.UnknownPurpose.Code, error.ErrorCode);
    }

    [Fact]
    public void Validate_WhenTheInterviewIsMissing_Fails()
    {
        var result = _validator.Validate(new IssueSocketTicketCommand(Guid.Empty, SocketTicketPurpose.LiveInterview));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(SocketTicketPurpose.LiveInterview)]
    [InlineData(SocketTicketPurpose.FeedbackDiscussion)]
    public void Validate_AcceptsEveryKnownPurpose(SocketTicketPurpose purpose)
    {
        var result = _validator.Validate(new IssueSocketTicketCommand(Guid.NewGuid(), purpose));

        Assert.True(result.IsValid);
    }
}
