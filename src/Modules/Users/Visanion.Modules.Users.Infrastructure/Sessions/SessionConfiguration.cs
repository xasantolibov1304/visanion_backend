namespace Visanion.Modules.Users.Infrastructure.Sessions;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Users.Domain.Sessions;
using Visanion.Modules.Users.Infrastructure.Identity;

internal sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    private const int TokenHashLength = 64;

    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.RefreshTokenHash).HasMaxLength(TokenHashLength).IsFixedLength().IsRequired();
        builder.Property(x => x.PreviousRefreshTokenHash).HasMaxLength(TokenHashLength).IsFixedLength();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.RefreshedOnUtc).IsRequired();
        builder.Property(x => x.ExpiresOnUtc).IsRequired();

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.RefreshTokenHash).IsUnique();
        builder.HasIndex(x => x.PreviousRefreshTokenHash);
        builder.HasIndex(x => x.UserId);
    }
}
