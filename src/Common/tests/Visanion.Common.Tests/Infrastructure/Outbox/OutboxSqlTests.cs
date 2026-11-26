namespace Visanion.Common.Tests.Infrastructure.Outbox;

using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.Outbox;

public class OutboxSqlTests
{
    [Fact]
    public void For_UsesTheModuleSchema()
    {
        var sql = OutboxSql.For("interviews");

        Assert.Contains("FROM interviews.outbox_messages", sql.SelectPending, StringComparison.Ordinal);
        Assert.Contains("FOR UPDATE SKIP LOCKED", sql.SelectPending, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("interviews; DROP TABLE users")]
    [InlineData("Interviews")]
    [InlineData("")]
    public void AddOutboxProcessor_RejectsInvalidSchemaNames(string schema) =>
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddOutboxProcessor(schema));
}
