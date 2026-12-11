namespace Visanion.Modules.Billing.UnitTests;

using Microsoft.Extensions.Options;
using Visanion.Modules.Billing.Application;
using Visanion.Modules.Billing.Application.Abstractions.Authentication;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Application.Abstractions.Users;
using Visanion.Modules.Billing.Domain.AiUsageRecords;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Domain.Packages;
using Visanion.Modules.Billing.Domain.UsageLimits;

internal static class TestData
{
    public static readonly DateTime Now = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);

    public static readonly Dictionary<string, string> Names = new() { ["en"] = "Starter", ["uz"] = "Boshlang'ich" };

    public static IOptions<BillingOptions> Options() =>
        Microsoft.Extensions.Options.Options.Create(new BillingOptions
        {
            ModelPrices = new Dictionary<string, ModelPrice>
            {
                ["claude-haiku"] = new() { InputPerMillion = 1m, OutputPerMillion = 5m, CacheReadPerMillion = 0.1m, CacheWritePerMillion = 1.25m },
                ["claude-haiku-5-5"] = new() { InputPerMillion = 0.1m, OutputPerMillion = 0.5m, CacheReadPerMillion = 0.01m, CacheWritePerMillion = 0.125m }
            }
        });

    public static Package Credits(int credits = 10, int validityDays = 60, int discussions = 2, int discussionMinutes = 5) =>
        Package.Create("starter-10", PackageKind.Credits, 4_900_000, Currency.UZS, credits, null, discussions, discussionMinutes, validityDays, 0, Names, Now);

    public static Package TimePass(int dailyLimit = 3, int validityDays = 30) =>
        Package.Create("pass-30", PackageKind.TimePass, 9_900_000, Currency.UZS, null, dailyLimit, 3, 10, validityDays, 1, Names, Now);
}

internal sealed class FakeUsageLimitRepository : IUsageLimitRepository
{
    public UsageLimit Current { get; } = new()
    {
        Id = UsageLimit.CurrentId,
        TrialInterviews = 1,
        TrialDocumentUploads = 1,
        TrialDocumentChecks = 1,
        DocumentUploadsPerDay = 10,
        DocumentChecksPerDay = 3,
        UpdatedOnUtc = TestData.Now
    };

    public Task<UsageLimit> GetCurrentAsync(CancellationToken cancellationToken = default) => Task.FromResult(Current);
}

internal sealed class FakeCurrentUser : ICurrentUser
{
    public Guid UserId { get; set; } = Guid.NewGuid();
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(0);
    }
}

internal sealed class FakeUsersService : IUsersService
{
    public HashSet<Guid> UserIds { get; } = [];

    public Task<bool> UserExistsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(UserIds.Contains(userId));
}

internal sealed class FakePackageRepository : IPackageRepository
{
    private readonly List<Package> _packages = [];

    public IReadOnlyCollection<Package> Packages => _packages;

    public Package Add(Package package)
    {
        _packages.Add(package);
        return package;
    }

    public Task<Package?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_packages.SingleOrDefault(package => package.Id == id));

    public Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(_packages.Exists(package => package.Code == code));

    public void Insert(Package package) => _packages.Add(package);
}

internal sealed class FakeBillingAccountRepository : IBillingAccountRepository
{
    private readonly List<BillingAccount> _accounts = [];

    public IReadOnlyCollection<BillingAccount> Accounts => _accounts;

    public Task<BillingAccount?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_accounts.SingleOrDefault(account => account.UserId == userId));

    public void Insert(BillingAccount account) => _accounts.Add(account);

    public Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _accounts.RemoveAll(item => item.UserId == userId);
        return Task.CompletedTask;
    }
}

internal sealed class FakeInterviewChargeRepository : IInterviewChargeRepository
{
    private readonly List<InterviewCharge> _charges = [];

    public IReadOnlyCollection<InterviewCharge> Charges => _charges;

    public Task<bool> IsChargedAsync(Guid interviewId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_charges.Exists(charge => charge.InterviewId == interviewId));

    public void Insert(InterviewCharge charge) => _charges.Add(charge);

    public Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _charges.RemoveAll(item => item.UserId == userId);
        return Task.CompletedTask;
    }
}

internal sealed class FakeAiUsageRecordRepository : IAiUsageRecordRepository
{
    private readonly List<AiUsageRecord> _records = [];

    public IReadOnlyCollection<AiUsageRecord> Records => _records;

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_records.Exists(record => record.Id == id));

    public void Insert(AiUsageRecord record) => _records.Add(record);

    public Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _records.RemoveAll(item => item.UserId == userId);
        return Task.CompletedTask;
    }
}
