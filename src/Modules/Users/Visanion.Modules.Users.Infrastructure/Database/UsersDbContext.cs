namespace Visanion.Modules.Users.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.UserConsents;
using Visanion.Modules.Users.Infrastructure.UserRoles;
using Visanion.Modules.Users.Infrastructure.Users;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Users);

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new UserConsentConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
    }
}
