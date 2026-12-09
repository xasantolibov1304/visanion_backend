namespace Visanion.Modules.Interviews.Infrastructure.Testimonials;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Interviews.Domain.Testimonials;
using Visanion.Modules.Interviews.Infrastructure.Database;

internal sealed class TestimonialRepository(InterviewsDbContext dbContext) : ITestimonialRepository
{
    public async Task<Testimonial?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Testimonials.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Testimonial?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.Testimonials.SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public void Insert(Testimonial testimonial) => dbContext.Testimonials.Add(testimonial);

    public void Remove(Testimonial testimonial) => dbContext.Testimonials.Remove(testimonial);
}
