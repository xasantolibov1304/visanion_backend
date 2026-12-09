namespace Visanion.Modules.Catalog.Infrastructure.Questions;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Catalog.Domain.Questions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("questions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasOne<VisaType>()
            .WithMany()
            .HasForeignKey(x => x.VisaTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Texts)
            .WithOne()
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Texts).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.VisaTypeId, x.SortOrder });
        builder.HasIndex(x => new { x.VisaTypeId, x.IsActive, x.SortOrder });
    }
}
