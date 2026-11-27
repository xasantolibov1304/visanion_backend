namespace Visanion.Modules.Billing.Infrastructure.BillingAccounts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Billing.Domain.BillingAccounts;

internal sealed class BillingAccountConfiguration : IEntityTypeConfiguration<BillingAccount>
{
    public void Configure(EntityTypeBuilder<BillingAccount> builder)
    {
        builder.ToTable("billing_accounts");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.UserId).ValueGeneratedNever();
        builder.Property(x => x.TrialInterviewsUsed).IsRequired().IsConcurrencyToken();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired().IsConcurrencyToken();

        builder.HasMany(x => x.Entitlements)
            .WithOne()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Entitlements).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
