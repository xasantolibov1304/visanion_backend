namespace Visanion.Modules.Interviews.Domain.Testimonials;

public interface ITestimonialRepository
{
    Task<Testimonial?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Testimonial?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    void Insert(Testimonial testimonial);

    void Remove(Testimonial testimonial);
}
