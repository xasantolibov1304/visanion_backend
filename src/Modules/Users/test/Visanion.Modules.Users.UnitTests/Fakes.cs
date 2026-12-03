namespace Visanion.Modules.Users.UnitTests;

using System.Data.Common;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Catalog;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Events;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Domain.Users;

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

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _users = [];
    private readonly List<User> _inserted = [];

    public IReadOnlyCollection<User> Inserted => _inserted;

    public User Add(Guid id)
    {
        var user = User.Create(id, "Aziz", "Karimov", "UZ", "uz", "Asia/Tashkent", new DateTime(2025, 12, 1, 0, 0, 0, DateTimeKind.Utc));
        _users[id] = user;
        return user;
    }

    public Task<User?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.GetValueOrDefault(id));

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.ContainsKey(id));

    public void Insert(User user)
    {
        _users[user.Id] = user;
        _inserted.Add(user);
    }
}

internal sealed class FakeAccountRepository : IAccountRepository
{
    private readonly Dictionary<Guid, Account> _accounts = [];

    public IReadOnlyCollection<Account> Accounts => _accounts.Values;

    public Account Add(Guid id, string email = "aziz@example.com", bool emailVerified = false)
    {
        var account = Account.Create(id, email, emailVerified, new DateTime(2025, 12, 1, 0, 0, 0, DateTimeKind.Utc));
        _accounts[id] = account;
        return account;
    }

    public Task<Account?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_accounts.GetValueOrDefault(id));

    public void Insert(Account account) => _accounts[account.Id] = account;

    public void Remove(Account account) => _accounts.Remove(account.Id);
}

internal sealed class FakeIdentityProviderClient(FakeUnitOfWork unitOfWork) : IIdentityProviderClient
{
    private static readonly DateTime IssuedOnUtc = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);

    public Guid NextAccountId { get; } = Guid.NewGuid();

    public Result<Guid>? CreateFailure { get; set; }

    public Result<IdentityTokens>? SignInFailure { get; set; }

    public Result? Failure { get; set; }

    public string[] TokenRoles { get; set; } = [];

    public bool TokenEmailVerified { get; set; }

    public string? CreatedEmail { get; private set; }

    public HashSet<Guid> DeletedAccounts { get; } = [];

    public HashSet<Guid> SignedOutEverywhere { get; } = [];

    public Dictionary<Guid, IReadOnlyCollection<string>> AssignedRoles { get; } = [];

    public Dictionary<Guid, IdentityProfile> Profiles { get; } = [];

    public List<Guid> VerificationEmails { get; } = [];

    public List<string> PasswordResetEmails { get; } = [];

    public List<string> ResentVerificationEmails { get; } = [];

    public List<string> SignedOutTokens { get; } = [];

    public int SaveCountAtFirstChange { get; private set; } = -1;

    public Task<Result<Guid>> CreateAccountAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        CreatedEmail = email;
        return Task.FromResult(CreateFailure ?? NextAccountId);
    }

    public Task<Result<IdentityTokens>> SignInAsync(string email, string password, CancellationToken cancellationToken = default) =>
        Task.FromResult(SignInFailure ?? Tokens(email));

    public Task<Result<IdentityTokens>> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default) =>
        Task.FromResult(SignInFailure ?? Tokens("aziz@example.com"));

    public Task<Result> SignOutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        SignedOutTokens.Add(refreshToken);
        return Task.FromResult(Failure ?? Result.Success());
    }

    public Task<Result> SignOutEverywhereAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Change(() => SignedOutEverywhere.Add(userId));

    public Task<Result> DeleteAccountAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Change(() => DeletedAccounts.Add(userId));

    public Task<Result> SetRolesAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default) =>
        Change(() => AssignedRoles[userId] = roles);

    public Task<Result> UpdateProfileAsync(Guid userId, IdentityProfile profile, CancellationToken cancellationToken = default) =>
        Change(() => Profiles[userId] = profile);

    public Task<Result> SendVerificationEmailAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        VerificationEmails.Add(userId);
        return Task.FromResult(Failure ?? Result.Success());
    }

    public Task<Result> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        ResentVerificationEmails.Add(email);
        return Task.FromResult(Failure ?? Result.Success());
    }

    public Task<Result> SendPasswordResetEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        PasswordResetEmails.Add(email);
        return Task.FromResult(Failure ?? Result.Success());
    }

    public Task<Result<IdentitySignInStatus>> GetSignInStatusAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Failure is { } failure
            ? Result.Failure<IdentitySignInStatus>(failure.Error)
            : Result.Success(new IdentitySignInStatus(false, 1, 2, IssuedOnUtc)));

    private Task<Result> Change(Action apply)
    {
        if (Failure is { } failure)
        {
            return Task.FromResult(failure);
        }

        if (SaveCountAtFirstChange < 0)
        {
            SaveCountAtFirstChange = unitOfWork.SaveCount;
        }

        apply();
        return Task.FromResult(Result.Success());
    }

    private IdentityTokens Tokens(string email) =>
        new(
            NextAccountId,
            email,
            TokenEmailVerified,
            TokenRoles,
            $"access-{NextAccountId}",
            IssuedOnUtc.AddMinutes(15),
            "refresh-1",
            IssuedOnUtc.AddDays(30));
}

internal sealed class FakeCatalogService : ICatalogService
{
    public HashSet<Guid> ActiveVisaTypeIds { get; } = [];

    public Task<bool> IsVisaTypeActiveAsync(Guid visaTypeId, CancellationToken cancellationToken = default) =>
        Task.FromResult(ActiveVisaTypeIds.Contains(visaTypeId));
}

internal sealed class FakeUserOnboardingRepository : IUserOnboardingRepository
{
    private readonly List<UserOnboarding> _onboardings = [];

    public IReadOnlyCollection<UserOnboarding> Onboardings => _onboardings;

    public UserOnboarding Add(Guid userId, Guid visaTypeId)
    {
        var onboarding = UserOnboarding.Start(userId, new DateTime(2025, 12, 1, 0, 0, 0, DateTimeKind.Utc));
        onboarding.ChooseVisaType(visaTypeId, onboarding.CompletedOnUtc);
        _onboardings.Add(onboarding);
        return onboarding;
    }

    public Task<UserOnboarding?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_onboardings.SingleOrDefault(onboarding => onboarding.UserId == userId));

    public void Insert(UserOnboarding onboarding) => _onboardings.Add(onboarding);
}

internal sealed class FakeTimeZoneContext : ITimeZoneContext
{
    public DateOnly TodayDate { get; set; } = new(2026, 1, 1);

    public DateOnly Today() => TodayDate;

    public DateTime ToLocal(DateTime utcDateTime) => utcDateTime;

    public DateTime StartOfTodayUtc() => TodayDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}

internal sealed class FakeAuditLog(FakeUnitOfWork unitOfWork) : IAuditLog
{
    private readonly List<(Guid UserId, string Resource, Guid ResourceId)> _views = [];

    public IReadOnlyCollection<(Guid UserId, string Resource, Guid ResourceId)> Views => _views;

    public void RecordView(Guid userId, string resource, Guid resourceId)
    {
        if (unitOfWork.SaveCount > 0)
        {
            throw new InvalidOperationException("Audit records must be added before saving");
        }

        _views.Add((userId, resource, resourceId));
    }
}

public sealed class DatabaseReachedException : Exception;

internal sealed class FakeDbConnectionFactory(FakeUnitOfWork unitOfWork) : IDbConnectionFactory
{
    public int SaveCountWhenOpened { get; private set; } = -1;

    public ValueTask<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        SaveCountWhenOpened = unitOfWork.SaveCount;
        throw new DatabaseReachedException();
    }
}

internal sealed class FakeEventOutbox(FakeUnitOfWork unitOfWork) : IEventOutbox
{
    private readonly List<IIntegrationEvent> _events = [];

    public IReadOnlyCollection<IIntegrationEvent> Events => _events;

    public void Add(IIntegrationEvent integrationEvent)
    {
        if (unitOfWork.SaveCount > 0)
        {
            throw new InvalidOperationException("Integration events must be added before saving");
        }

        _events.Add(integrationEvent);
    }
}
