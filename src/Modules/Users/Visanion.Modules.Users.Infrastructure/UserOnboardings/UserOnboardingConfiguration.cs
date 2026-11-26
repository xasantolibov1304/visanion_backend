namespace Visanion.Modules.Users.Infrastructure.UserOnboardings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Domain.Users;

internal sealed class UserOnboardingConfiguration : IEntityTypeConfiguration<UserOnboarding>
{
    private const string Ds160StatusColumn = "ds160_status";

    public void Configure(EntityTypeBuilder<UserOnboarding> builder)
    {
        builder.ToTable("user_onboardings");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.UserId).ValueGeneratedNever();
        builder.Property(x => x.VisaTypeId).IsRequired();
        builder.Property(x => x.Ds160Status).HasColumnName(Ds160StatusColumn).IsRequired();
        builder.Property(x => x.PreviousVisaOutcome).IsRequired();
        builder.Property(x => x.EnglishLevel).IsRequired();
        builder.PrimitiveCollection(x => x.ReadyDocuments).IsRequired();
        builder.PrimitiveCollection(x => x.Concerns).IsRequired();
        builder.Property(x => x.CompletedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<UserOnboarding>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.VisaTypeId);
    }
}
