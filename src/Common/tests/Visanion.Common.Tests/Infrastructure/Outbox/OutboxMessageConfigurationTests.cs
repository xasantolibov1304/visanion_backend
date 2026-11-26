namespace Visanion.Common.Tests.Infrastructure.Outbox;

using Microsoft.EntityFrameworkCore;
using Visanion.Common.Infrastructure.Outbox;

public class OutboxMessageConfigurationTests
{
    [Fact]
    public void ApplyOutbox_MapsEveryColumnTheProcessorUses()
    {
        using var context = new OutboxTestDbContext();

        var entity = context.Model.FindEntityType(typeof(OutboxMessage))!;
        string[] columns = [.. entity.GetProperties().Select(property => property.GetColumnName()).Order(StringComparer.Ordinal)];

        Assert.Equal("outbox_messages", entity.GetTableName());
        Assert.Equal("interviews", entity.GetSchema());
        Assert.Equal(
            ["attempt_count", "content", "error", "id", "occurred_on_utc", "processed_on_utc", "type"],
            columns);
        Assert.Equal("jsonb", entity.FindProperty(nameof(OutboxMessage.Content))!.GetColumnType());
    }

    private sealed class OutboxTestDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseNpgsql("Host=localhost").UseSnakeCaseNamingConvention();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("interviews");
            modelBuilder.ApplyOutbox();
        }
    }
}
