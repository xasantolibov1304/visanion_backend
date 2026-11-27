namespace Visanion.Modules.Documents.Infrastructure.DocumentChecks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Domain.DocumentChecks;

internal sealed class DocumentCheckConfiguration : IEntityTypeConfiguration<DocumentCheck>
{
    public void Configure(EntityTypeBuilder<DocumentCheck> builder)
    {
        builder.ToTable("document_checks");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CountryCode).HasMaxLength(DocumentLimits.CountryCodeLength).IsFixedLength().IsRequired();
        builder.Property(x => x.VisaTypeCode).HasMaxLength(DocumentLimits.VisaTypeCodeMaxLength).IsRequired();
        builder.Property(x => x.Language).HasMaxLength(DocumentLimits.LanguageMaxLength).IsRequired();
        builder.Property(x => x.DocumentIds).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.Summary).HasMaxLength(DocumentLimits.SummaryMaxLength);
        builder.Property(x => x.FailureCode).HasMaxLength(DocumentLimits.FailureCodeMaxLength);
        builder.Property(x => x.RequestedOnUtc).IsRequired();

        builder.HasMany(x => x.Findings)
            .WithOne()
            .HasForeignKey(x => x.DocumentCheckId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Findings).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.UserId, x.RequestedOnUtc });
        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter($"status = {(int)DocumentCheckStatus.Pending}");
    }
}
