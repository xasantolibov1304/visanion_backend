namespace Visanion.Modules.Catalog.Infrastructure.PromptVersions;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Application.PromptVersions;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed class PromptVersionConfiguration : IEntityTypeConfiguration<PromptVersion>
{
    public void Configure(EntityTypeBuilder<PromptVersion> builder)
    {
        builder.ToTable("prompt_versions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Purpose).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.Text).HasMaxLength(PromptVersionLimits.TextMaxLength).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(PromptVersionLimits.DescriptionMaxLength).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasOne<VisaType>()
            .WithMany()
            .HasForeignKey(x => x.VisaTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.Purpose, x.VisaTypeId, x.Version }).IsUnique();
        builder.HasIndex(x => new { x.Purpose, x.VisaTypeId, x.Status });
    }
}
