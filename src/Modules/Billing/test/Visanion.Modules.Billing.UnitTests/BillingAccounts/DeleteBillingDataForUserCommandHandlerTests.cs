namespace Visanion.Modules.Billing.UnitTests.BillingAccounts;

using Visanion.Modules.Billing.Application.BillingAccounts.DeleteBillingDataForUser;
using Visanion.Modules.Billing.Domain.AiUsageRecords;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.InterviewCharges;

public class DeleteBillingDataForUserCommandHandlerTests
{
    private readonly FakeBillingAccountRepository _accounts = new();
    private readonly FakeInterviewChargeRepository _charges = new();
    private readonly FakeAiUsageRecordRepository _usage = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_DeletesTheUsersAccountChargesAndUsageOnly()
    {
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        _accounts.Insert(BillingAccount.Open(userId, TestData.Now));
        _accounts.Insert(BillingAccount.Open(otherUserId, TestData.Now));
        _charges.Insert(InterviewCharge.Create(Guid.NewGuid(), userId, ChargeKind.Trial, null, TestData.Now));
        _usage.Insert(AiUsageRecord.Create(Guid.NewGuid(), userId, "Interviews", Guid.NewGuid(), "InterviewConsul", TestData.Now));

        var result = await Handler().Handle(new DeleteBillingDataForUserCommand(userId), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(otherUserId, Assert.Single(_accounts.Accounts).UserId);
        Assert.Empty(_charges.Charges);
        Assert.Empty(_usage.Records);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    private DeleteBillingDataForUserCommandHandler Handler() => new(_unitOfWork, _accounts, _charges, _usage);
}
