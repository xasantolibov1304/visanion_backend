namespace Visanion.Modules.Interviews.Infrastructure.InterviewTurns;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

internal sealed class InterviewTurnConfiguration : IEntityTypeConfiguration<InterviewTurn>
{
    public void Configure(EntityTypeBuilder<InterviewTurn> builder)
    {
        builder.ToTable("interview_turns");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Number).IsRequired();
        builder.Property(x => x.Answer).HasMaxLength(InterviewLimits.AnswerMaxLength);
        builder.Property(x => x.OpenedOnUtc).IsRequired();

        builder.HasIndex(x => new { x.InterviewId, x.Number }).IsUnique();
    }
}
