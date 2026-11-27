namespace Visanion.Modules.Billing.Infrastructure.Entitlements;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Billing.Domain.Entitlements;
using Visanion.Modules.Billing.Domain.Packages;

internal sealed class EntitlementConfiguration : IEntityTypeConfiguration<Entitlement>
{
    public void Configure(EntityTypeBuilder<Entitlement> builder)
    {
        builder.ToTable("entitlements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Kind).IsRequired();
        builder.Property(x => x.Source).IsRequired();
        builder.Property(x => x.CreditsUsed).IsRequired().IsConcurrencyToken();
        builder.Property(x => x.GrantedOnUtc).IsRequired();
        builder.Property(x => x.ExpiresOnUtc).IsRequired();

        builder.HasOne<Package>()
            .WithMany()
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.ExpiresOnUtc });
    }
}
