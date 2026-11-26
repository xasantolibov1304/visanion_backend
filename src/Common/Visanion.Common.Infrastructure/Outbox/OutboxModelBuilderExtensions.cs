namespace Visanion.Common.Infrastructure.Outbox;

using Microsoft.EntityFrameworkCore;

public static class OutboxModelBuilderExtensions
{
    public static ModelBuilder ApplyOutbox(this ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
}
