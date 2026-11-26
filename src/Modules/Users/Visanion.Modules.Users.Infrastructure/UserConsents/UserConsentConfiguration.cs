namespace Visanion.Modules.Users.Infrastructure.UserConsents;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Users.Application.UserConsents;
using Visanion.Modules.Users.Domain.UserConsents;

internal sealed class UserConsentConfiguration : IEntityTypeConfiguration<UserConsent>
{
    public void Configure(EntityTypeBuilder<UserConsent> builder)
    {
        builder.ToTable("user_consents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Type).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(UserConsentLimits.VersionMaxLength).IsRequired();
        builder.Property(x => x.GrantedOnUtc).IsRequired();

        builder.Ignore(x => x.IsActive);

        builder.HasIndex(x => new { x.UserId, x.Type })
            .IsUnique()
            .HasFilter("withdrawn_on_utc IS NULL");
    }
}
