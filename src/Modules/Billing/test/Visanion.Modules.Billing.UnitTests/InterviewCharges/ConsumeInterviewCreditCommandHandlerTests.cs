namespace Visanion.Modules.Billing.UnitTests.InterviewCharges;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Billing.Application.InterviewCharges.ConsumeInterviewCredit;
using Visanion.Modules.Billing.Domain.InterviewCharges;

public class ConsumeInterviewCreditCommandHandlerTests
{
    private readonly FakeBillingAccountRepository _accounts = new();
    private readonly FakeInterviewChargeRepository _charges = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public async Task Handle_ChargesTheFirstInterviewToTheTrial()
    {
        var interviewId = Guid.NewGuid();

        var result = await Handler().Handle(new ConsumeInterviewCreditCommand(interviewId, _userId, 3), default);

        Assert.True(result.IsSuccess);
        var charge = Assert.Single(_charges.Charges);
        Assert.Equal(interviewId, charge.InterviewId);
        Assert.Equal(ChargeKind.Trial, charge.Kind);
        Assert.Equal(1, Assert.Single(_accounts.Accounts).TrialInterviewsUsed);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenDeliveredTwice_ChargesOnce()
    {
        var command = new ConsumeInterviewCreditCommand(Guid.NewGuid(), _userId, 3);

        await Handler().Handle(command, default);
        var second = await Handler().Handle(command, default);

        Assert.True(second.IsSuccess);
        Assert.Single(_charges.Charges);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenNoQuestionWasAnswered_ChargesNothing()
    {
        var result = await Handler().Handle(new ConsumeInterviewCreditCommand(Guid.NewGuid(), _userId, 0), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_charges.Charges);
        Assert.Empty(_accounts.Accounts);
    }

    private ConsumeInterviewCreditCommandHandler Handler() =>
        new(_unitOfWork, _accounts, _charges, new FakeClock(), TestData.Options());
}
