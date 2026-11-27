namespace Visanion.Modules.Interviews.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Infrastructure.Interviews;
using Visanion.Modules.Interviews.Infrastructure.InterviewTurns;

public sealed class InterviewsDbContext(DbContextOptions<InterviewsDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Interview> Interviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Interviews);

        modelBuilder.ApplyConfiguration(new InterviewConfiguration());
        modelBuilder.ApplyConfiguration(new InterviewTurnConfiguration());
        modelBuilder.ApplyOutbox();
    }
}
