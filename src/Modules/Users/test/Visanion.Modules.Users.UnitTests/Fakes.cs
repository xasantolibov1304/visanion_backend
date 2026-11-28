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
using Visanion.Modules.Users.Domain.Sessions;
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

internal sealed class FakeIdentityProvider : IIdentityProvider
{
    public Result<Guid> RegisterResult { get; set; } = Guid.NewGuid();

    public Result<Guid> VerifyResult { get; set; } = Guid.NewGuid();

    public string? RegisteredEmail { get; private set; }

    public Task<Result<Guid>> RegisterAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        RegisteredEmail = email;
        return Task.FromResult(RegisterResult);
    }

    public Task<Result<Guid>> VerifyPasswordAsync(string email, string password, CancellationToken cancellationToken = default) =>
        Task.FromResult(VerifyResult);

    public HashSet<Guid> AccountIds { get; } = [];

    public Task<bool> AccountExistsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(AccountIds.Contains(userId));

    public Task<bool> RemoveAccountAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(AccountIds.Remove(userId));
}

internal sealed class FakeAccessTokenIssuer : IAccessTokenIssuer
{
    public IReadOnlyCollection<string>? IssuedRoles { get; private set; }

    public string? IssuedTimeZone { get; private set; }

    public AccessToken Issue(Guid userId, IReadOnlyCollection<string> roles, string? timeZone, DateTime utcNow)
    {
        IssuedRoles = roles;
        IssuedTimeZone = timeZone;
        return new AccessToken($"access-{userId}", utcNow.AddMinutes(15));
    }
}

internal sealed class FakeRefreshTokenGenerator : IRefreshTokenGenerator
{
    private int _next;

    public TimeSpan Lifetime => TimeSpan.FromDays(30);

    public RefreshToken Generate()
    {
        var value = $"refresh-{++_next}";
        return new RefreshToken(value, HashOf(value));
    }

    public string HashOf(string token) => $"hash:{token}";
}

internal sealed class FakeSessionRepository : ISessionRepository
{
    private readonly List<Session> _sessions = [];

    public IReadOnlyCollection<Session> Sessions => _sessions;

    public Task<Session?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken = default) =>
        Task.FromResult(_sessions.SingleOrDefault(session =>
            session.RefreshTokenHash == refreshTokenHash || session.PreviousRefreshTokenHash == refreshTokenHash));

    public void Insert(Session session) => _sessions.Add(session);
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
