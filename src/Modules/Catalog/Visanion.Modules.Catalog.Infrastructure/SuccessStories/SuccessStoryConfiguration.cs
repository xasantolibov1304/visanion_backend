namespace Visanion.Modules.Catalog.Infrastructure.SuccessStories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed class SuccessStoryConfiguration : IEntityTypeConfiguration<SuccessStory>
{
    private const int ImageKeyMaxLength = 200;

    public void Configure(EntityTypeBuilder<SuccessStory> builder)
    {
        builder.ToTable("success_stories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.ImageKey).HasMaxLength(ImageKeyMaxLength);
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasOne<VisaType>()
            .WithMany()
            .HasForeignKey(x => x.VisaTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Texts)
            .WithOne()
            .HasForeignKey(x => x.SuccessStoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Texts).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.IsPublished, x.SortOrder });
    }
}
