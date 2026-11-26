namespace Visanion.Modules.Users.Infrastructure.UserRoles;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Users.Domain.UserRoles;

internal sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    private const int RoleMaxLength = 16;

    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("user_roles");

        builder.HasKey(x => new { x.UserId, x.Role });

        builder.Property(x => x.Role).HasMaxLength(RoleMaxLength);
    }
}
