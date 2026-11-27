namespace Visanion.Modules.Billing.Infrastructure.PackageTranslations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Common.Application.Localization;
using Visanion.Modules.Billing.Application.Packages;
using Visanion.Modules.Billing.Domain.PackageTranslations;

internal sealed class PackageTranslationConfiguration : IEntityTypeConfiguration<PackageTranslation>
{
    public void Configure(EntityTypeBuilder<PackageTranslation> builder)
    {
        builder.ToTable("package_translations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Locale).HasMaxLength(TranslationLimits.LocaleMaxLength).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(PackageLimits.NameMaxLength).IsRequired();

        builder.HasIndex(x => new { x.PackageId, x.Locale }).IsUnique();
    }
}
