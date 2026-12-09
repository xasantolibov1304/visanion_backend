namespace Visanion.Modules.Interviews.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.SocketTickets;
using Visanion.Modules.Interviews.Domain.Testimonials;
using Visanion.Modules.Interviews.Infrastructure.AnswerReviews;
using Visanion.Modules.Interviews.Infrastructure.FeedbackCriteria;
using Visanion.Modules.Interviews.Infrastructure.FeedbackReports;
using Visanion.Modules.Interviews.Infrastructure.InterviewTurns;
using Visanion.Modules.Interviews.Infrastructure.Interviews;
using Visanion.Modules.Interviews.Infrastructure.SocketTickets;
using Visanion.Modules.Interviews.Infrastructure.Testimonials;

public sealed class InterviewsDbContext(DbContextOptions<InterviewsDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Interview> Interviews { get; set; }

    internal DbSet<FeedbackReport> FeedbackReports { get; set; }

    internal DbSet<SocketTicket> SocketTickets { get; set; }

    internal DbSet<Testimonial> Testimonials { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Interviews);

        modelBuilder.ApplyConfiguration(new InterviewConfiguration());
        modelBuilder.ApplyConfiguration(new InterviewTurnConfiguration());
        modelBuilder.ApplyConfiguration(new FeedbackReportConfiguration());
        modelBuilder.ApplyConfiguration(new FeedbackCriterionConfiguration());
        modelBuilder.ApplyConfiguration(new AnswerReviewConfiguration());
        modelBuilder.ApplyConfiguration(new SocketTicketConfiguration());
        modelBuilder.ApplyConfiguration(new TestimonialConfiguration());
        modelBuilder.ApplyOutbox();
    }
}
