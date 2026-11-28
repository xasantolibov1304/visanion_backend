namespace Visanion.Modules.Catalog.Infrastructure.VisaTypes;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Application.VisaTypes;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed class VisaTypeConfiguration : IEntityTypeConfiguration<VisaType>
{
    public void Configure(EntityTypeBuilder<VisaType> builder)
    {
        builder.ToTable("visa_types");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Code).HasMaxLength(VisaTypeLimits.CodeMaxLength).IsRequired();
        builder.PrimitiveCollection(x => x.RequiredDocumentKinds)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired()
            .ElementType(element => element.HasConversion<string>());
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasOne<Country>()
            .WithMany()
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Names)
            .WithOne()
            .HasForeignKey(x => x.VisaTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Names).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.CountryId, x.Code }).IsUnique();
    }
}
