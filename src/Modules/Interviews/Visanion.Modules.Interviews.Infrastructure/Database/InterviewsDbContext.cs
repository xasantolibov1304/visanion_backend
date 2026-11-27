namespace Visanion.Modules.Interviews.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Infrastructure.AnswerReviews;
using Visanion.Modules.Interviews.Infrastructure.FeedbackCriteria;
using Visanion.Modules.Interviews.Infrastructure.FeedbackReports;
using Visanion.Modules.Interviews.Infrastructure.Interviews;
using Visanion.Modules.Interviews.Infrastructure.InterviewTurns;

public sealed class InterviewsDbContext(DbContextOptions<InterviewsDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Interview> Interviews { get; set; }

    internal DbSet<FeedbackReport> FeedbackReports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Interviews);

        modelBuilder.ApplyConfiguration(new InterviewConfiguration());
        modelBuilder.ApplyConfiguration(new InterviewTurnConfiguration());
        modelBuilder.ApplyConfiguration(new FeedbackReportConfiguration());
        modelBuilder.ApplyConfiguration(new FeedbackCriterionConfiguration());
        modelBuilder.ApplyConfiguration(new AnswerReviewConfiguration());
        modelBuilder.ApplyOutbox();
    }
}
