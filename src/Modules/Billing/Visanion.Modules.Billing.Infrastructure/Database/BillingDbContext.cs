namespace Visanion.Modules.Billing.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.AiUsageRecords;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Domain.Packages;
using Visanion.Modules.Billing.Domain.UsageLimits;
using Visanion.Modules.Billing.Infrastructure.AiUsageRecords;
using Visanion.Modules.Billing.Infrastructure.BillingAccounts;
using Visanion.Modules.Billing.Infrastructure.Entitlements;
using Visanion.Modules.Billing.Infrastructure.InterviewCharges;
using Visanion.Modules.Billing.Infrastructure.Packages;
using Visanion.Modules.Billing.Infrastructure.PackageTranslations;
using Visanion.Modules.Billing.Infrastructure.UsageLimits;

public sealed class BillingDbContext(DbContextOptions<BillingDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Package> Packages { get; set; }

    internal DbSet<BillingAccount> Accounts { get; set; }

    internal DbSet<InterviewCharge> InterviewCharges { get; set; }

    internal DbSet<AiUsageRecord> AiUsageRecords { get; set; }

    internal DbSet<UsageLimit> UsageLimits { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Billing);

        modelBuilder.ApplyConfiguration(new PackageConfiguration());
        modelBuilder.ApplyConfiguration(new PackageTranslationConfiguration());
        modelBuilder.ApplyConfiguration(new BillingAccountConfiguration());
        modelBuilder.ApplyConfiguration(new EntitlementConfiguration());
        modelBuilder.ApplyConfiguration(new InterviewChargeConfiguration());
        modelBuilder.ApplyConfiguration(new AiUsageRecordConfiguration());
        modelBuilder.ApplyConfiguration(new UsageLimitConfiguration());
    }
}
