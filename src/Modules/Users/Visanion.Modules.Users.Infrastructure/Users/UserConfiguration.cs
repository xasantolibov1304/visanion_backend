namespace Visanion.Modules.Users.Infrastructure.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Users.Application.Users;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.Identity;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.FirstName).HasMaxLength(UserProfileLimits.NameMaxLength).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(UserProfileLimits.NameMaxLength).IsRequired();
        builder.Property(x => x.CountryCode).HasMaxLength(UserProfileLimits.CountryCodeLength).IsFixedLength().IsRequired();
        builder.Property(x => x.PreferredLocale).HasMaxLength(UserProfileLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.TimeZone).HasMaxLength(UserProfileLimits.TimeZoneMaxLength).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasOne<Account>()
            .WithOne()
            .HasForeignKey<User>(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Consents)
            .WithOne()
            .HasForeignKey(x => x.UserId);

        builder.HasMany(x => x.Roles)
            .WithOne()
            .HasForeignKey(x => x.UserId);

        builder.Navigation(x => x.Consents).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Roles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
