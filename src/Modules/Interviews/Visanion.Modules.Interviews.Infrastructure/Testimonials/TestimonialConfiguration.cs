namespace Visanion.Modules.Interviews.Infrastructure.Testimonials;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Testimonials;
using Visanion.Modules.Interviews.Domain.Testimonials;

internal sealed class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    private const int AuthorNameMaxLength = 120;

    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.ToTable("testimonials");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Text).HasMaxLength(TestimonialLimits.TextMaxLength).IsRequired();
        builder.Property(x => x.AuthorName).HasMaxLength(AuthorNameMaxLength).IsRequired();
        builder.Property(x => x.CountryCode).HasMaxLength(InterviewLimits.CountryCodeLength).IsFixedLength().IsRequired();
        builder.Property(x => x.VisaTypeCode).HasMaxLength(InterviewLimits.VisaTypeCodeMaxLength).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasIndex(x => x.UserId).IsUnique();
        builder.HasIndex(x => new { x.Status, x.ModeratedOnUtc });
    }
}
