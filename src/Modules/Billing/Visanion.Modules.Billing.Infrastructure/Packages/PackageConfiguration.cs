namespace Visanion.Modules.Billing.Infrastructure.Packages;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Billing.Application.Packages;
using Visanion.Modules.Billing.Domain.Packages;

internal sealed class PackageConfiguration : IEntityTypeConfiguration<Package>
{
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.ToTable("packages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Code).HasMaxLength(PackageLimits.CodeMaxLength).IsRequired();
        builder.Property(x => x.Kind).IsRequired();
        builder.Property(x => x.PriceAmount).IsRequired();
        builder.Property(x => x.Currency).HasConversion<string>().HasMaxLength(PackageLimits.CurrencyLength).IsFixedLength().IsRequired();
        builder.Property(x => x.ValidityDays).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasMany(x => x.Names)
            .WithOne()
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Names).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => x.Code).IsUnique();
    }
}
