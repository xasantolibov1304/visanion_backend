namespace Visanion.Modules.Interviews.Infrastructure.SocketTickets;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.SocketTickets;

internal sealed class SocketTicketConfiguration : IEntityTypeConfiguration<SocketTicket>
{
    private const int TokenHashLength = 64;

    public void Configure(EntityTypeBuilder<SocketTicket> builder)
    {
        builder.ToTable("socket_tickets");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TokenHash).HasMaxLength(TokenHashLength).IsFixedLength().IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Purpose).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.ExpiresOnUtc).IsRequired();

        builder.HasOne<Interview>()
            .WithMany()
            .HasForeignKey(x => x.InterviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.TokenHash).IsUnique();
        builder.HasIndex(x => x.ExpiresOnUtc);
        builder.HasIndex(x => x.UserId);
    }
}
