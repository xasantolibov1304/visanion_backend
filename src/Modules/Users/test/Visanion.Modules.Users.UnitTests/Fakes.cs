namespace Visanion.Modules.Users.UnitTests;

using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Data;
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
