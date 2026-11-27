namespace Visanion.Modules.Billing.Infrastructure.InterviewCharges;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Billing.Domain.InterviewCharges;

internal sealed class InterviewChargeConfiguration : IEntityTypeConfiguration<InterviewCharge>
{
    public void Configure(EntityTypeBuilder<InterviewCharge> builder)
    {
        builder.ToTable("interview_charges");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Kind).IsRequired();
        builder.Property(x => x.ChargedOnUtc).IsRequired();

        builder.HasIndex(x => x.InterviewId).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.ChargedOnUtc });
    }
}
