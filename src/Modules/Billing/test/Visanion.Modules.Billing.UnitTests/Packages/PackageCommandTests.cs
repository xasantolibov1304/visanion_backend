namespace Visanion.Modules.Billing.UnitTests.Packages;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Billing.Application.Packages.CreatePackage;
using Visanion.Modules.Billing.Application.Packages.UpdatePackage;
using Visanion.Modules.Billing.Domain.Packages;

public class PackageCommandTests
{
    private static readonly CreatePackageCommand Create = new()
    {
        Code = "starter-10",
        Kind = PackageKind.Credits,
        PriceAmount = 4_900_000,
        Currency = Currency.UZS,
        InterviewCredits = 10,
        FeedbackDiscussionsPerInterview = 2,
        FeedbackDiscussionMinutes = 5,
        ValidityDays = 60,
        Names = TestData.Names
    };

    private readonly FakePackageRepository _packages = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Create_SavesAnInactivePackage()
    {
        var result = await new CreatePackageCommandHandler(_unitOfWork, _packages, new FakeClock()).Handle(Create, default);

        Assert.True(result.IsSuccess);
        var package = Assert.Single(_packages.Packages);
        Assert.False(package.IsActive);
        Assert.Equal(10, package.InterviewCredits);
        Assert.Equal(2, package.FeedbackDiscussionsPerInterview);
        Assert.Equal(5, package.FeedbackDiscussionMinutes);
        Assert.Equal(2, package.Names.Count);
    }

    [Fact]
    public async Task Create_WhenTheCodeIsTaken_ReportsCodeTaken()
    {
        _packages.Add(TestData.Credits());

        var result = await new CreatePackageCommandHandler(_unitOfWork, _packages, new FakeClock()).Handle(Create, default);

        Assert.Equal(PackageErrors.CodeTaken, result.Error);
    }

    [Theory]
    [InlineData("Starter 10", Currency.UZS, 10, true)]
    [InlineData("starter-10", (Currency)99, 10, true)]
    [InlineData("starter-10", Currency.UZS, null, true)]
    [InlineData("starter-10", Currency.UZS, 10, false)]
    [InlineData("starter-10", Currency.USD, 10, false)]
    public void CreateValidator_ChecksCodeCurrencyAndCredits(string code, Currency currency, int? credits, bool fails)
    {
        var result = new CreatePackageCommandValidator().Validate(
            Create with { Code = code, Currency = currency, InterviewCredits = credits });

        Assert.Equal(fails, !result.IsValid);
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(3, 10, false)]
    [InlineData(2, 0, true)]
    [InlineData(-1, 5, true)]
    [InlineData(21, 5, true)]
    [InlineData(2, 11, true)]
    public void CreateValidator_ChecksTheFeedbackDiscussionTerms(int discussions, int minutes, bool fails)
    {
        var result = new CreatePackageCommandValidator().Validate(
            Create with { FeedbackDiscussionsPerInterview = discussions, FeedbackDiscussionMinutes = minutes });

        Assert.Equal(fails, !result.IsValid);
    }

    [Fact]
    public void CreateValidator_RequiresADailyLimitForATimePass()
    {
        var result = new CreatePackageCommandValidator().Validate(
            Create with { Kind = PackageKind.TimePass, InterviewCredits = null, DailyInterviewLimit = null });

        Assert.Contains(result.Errors, error => error.ErrorCode == PackageErrors.DailyLimitRequired.Code);
    }

    [Fact]
    public async Task Update_ActivatesThePackageAndKeepsItsKind()
    {
        var package = _packages.Add(TestData.Credits());

        var result = await new UpdatePackageCommandHandler(_unitOfWork, _packages, new FakeClock()).Handle(
            new UpdatePackageCommand
            {
                Id = package.Id,
                PriceAmount = 5_900_000,
                Currency = Currency.UZS,
                InterviewCredits = 12,
                DailyInterviewLimit = 5,
                ValidityDays = 90,
                IsActive = true,
                Names = TestData.Names
            },
            default);

        Assert.True(result.IsSuccess);
        Assert.True(package.IsActive);
        Assert.Equal(12, package.InterviewCredits);
        Assert.Null(package.DailyInterviewLimit);
        Assert.Equal(PackageKind.Credits, package.Kind);
    }
}
