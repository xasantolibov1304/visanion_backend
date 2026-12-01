namespace Visanion.Modules.Users.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.Accounts;
using Visanion.Modules.Users.Infrastructure.UserConsents;
using Visanion.Modules.Users.Infrastructure.UserOnboardings;
using Visanion.Modules.Users.Infrastructure.UserRoles;
using Visanion.Modules.Users.Infrastructure.Users;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options), IUnitOfWork
{
    internal DbSet<Account> Accounts { get; set; }

    internal DbSet<User> Profiles { get; set; }

    internal DbSet<UserOnboarding> Onboardings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Users);

        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new UserConsentConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
        modelBuilder.ApplyConfiguration(new UserOnboardingConfiguration());
        modelBuilder.ApplyOutbox();
    }
}
