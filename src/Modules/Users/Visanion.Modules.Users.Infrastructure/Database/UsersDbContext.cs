namespace Visanion.Modules.Users.Infrastructure.Database;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.Onboardings;
using Visanion.Modules.Users.Domain.Sessions;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.Identity;
using Visanion.Modules.Users.Infrastructure.OnboardingAnswers;
using Visanion.Modules.Users.Infrastructure.Onboardings;
using Visanion.Modules.Users.Infrastructure.Sessions;
using Visanion.Modules.Users.Infrastructure.UserConsents;
using Visanion.Modules.Users.Infrastructure.UserRoles;
using Visanion.Modules.Users.Infrastructure.Users;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options)
    : IdentityUserContext<Account, Guid>(options), IUnitOfWork
{
    internal DbSet<User> Profiles { get; set; }

    internal DbSet<Session> Sessions { get; set; }

    internal DbSet<Onboarding> Onboardings { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(Schemas.Users);

        builder.ApplyIdentityTables();
        builder.ApplyConfiguration(new UserConfiguration());
        builder.ApplyConfiguration(new UserConsentConfiguration());
        builder.ApplyConfiguration(new UserRoleConfiguration());
        builder.ApplyConfiguration(new SessionConfiguration());
        builder.ApplyConfiguration(new OnboardingConfiguration());
        builder.ApplyConfiguration(new OnboardingAnswerConfiguration());
    }
}
