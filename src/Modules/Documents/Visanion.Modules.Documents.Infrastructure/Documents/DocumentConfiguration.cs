namespace Visanion.Modules.Documents.Infrastructure.Documents;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Domain.Documents;

internal sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CountryCode).HasMaxLength(DocumentLimits.CountryCodeLength).IsFixedLength().IsRequired();
        builder.Property(x => x.VisaTypeCode).HasMaxLength(DocumentLimits.VisaTypeCodeMaxLength).IsRequired();
        builder.Property(x => x.Kind).HasMaxLength(DocumentLimits.KindMaxLength).IsRequired();
        builder.Property(x => x.FileName).HasMaxLength(DocumentLimits.FileNameMaxLength).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(DocumentLimits.ContentTypeMaxLength).IsRequired();
        builder.Property(x => x.StorageKey).HasMaxLength(DocumentLimits.StorageKeyMaxLength).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.FailureCode).HasMaxLength(DocumentLimits.FailureCodeMaxLength);
        builder.Property(x => x.UploadedOnUtc).IsRequired();
        builder.Property(x => x.FileExpiresOnUtc).IsRequired();

        builder.HasMany(x => x.Fields)
            .WithOne()
            .HasForeignKey(x => x.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Fields).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => x.StorageKey).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.UploadedOnUtc });
        builder.HasIndex(x => x.FileExpiresOnUtc).HasFilter("file_deleted_on_utc IS NULL");
    }
}
