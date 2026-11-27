namespace Visanion.Modules.Billing.UnitTests.BillingAccounts;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Billing.Application.BillingAccounts.GrantPackage;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.Entitlements;
using Visanion.Modules.Billing.Domain.Packages;

public class GrantPackageCommandHandlerTests
{
    private readonly FakeBillingAccountRepository _accounts = new();
    private readonly FakePackageRepository _packages = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCurrentUser _admin = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Package _package;

    public GrantPackageCommandHandlerTests()
    {
        _users.UserIds.Add(_userId);
        _package = _packages.Add(TestData.Credits());
    }

    [Fact]
    public async Task Handle_GrantsThePackageAndRecordsTheAdmin()
    {
        var result = await Handler().Handle(new GrantPackageCommand(_userId, _package.Id), default);

        Assert.True(result.IsSuccess);
        var entitlement = Assert.Single(Assert.Single(_accounts.Accounts).Entitlements);
        Assert.Equal(result.Data, entitlement.Id);
        Assert.Equal(EntitlementSource.Admin, entitlement.Source);
        Assert.Equal(_admin.UserId, entitlement.GrantedByUserId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheUserDoesNotExist_ReportsUserNotFound()
    {
        var result = await Handler().Handle(new GrantPackageCommand(Guid.NewGuid(), _package.Id), default);

        Assert.Equal(BillingAccountErrors.UserNotFound, result.Error);
        Assert.Empty(_accounts.Accounts);
    }

    [Fact]
    public async Task Handle_WhenThePackageDoesNotExist_ReportsPackageNotFound()
    {
        var result = await Handler().Handle(new GrantPackageCommand(_userId, Guid.NewGuid()), default);

        Assert.Equal(PackageErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private GrantPackageCommandHandler Handler() =>
        new(_unitOfWork, _accounts, _packages, _users, _admin, new FakeClock());
}
