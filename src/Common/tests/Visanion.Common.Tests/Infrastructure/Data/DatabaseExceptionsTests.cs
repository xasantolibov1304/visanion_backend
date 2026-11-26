namespace Visanion.Common.Tests.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Npgsql;
using Visanion.Common.Application.Exceptions;
using Visanion.Common.Infrastructure.Data;

public class DatabaseExceptionsTests
{
    [Fact]
    public void IsUniqueViolation_FindsTheViolationInsideWrappedExceptions()
    {
        var violation = new PostgresException("duplicate key", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation);
        var exception = new VisanionException("StartInterviewCommand", new DbUpdateException("save failed", violation));

        Assert.True(DatabaseExceptions.IsUniqueViolation(exception));
    }

    [Fact]
    public void IsUniqueViolation_WhenAnotherDatabaseError_ReturnsFalse()
    {
        var exception = new PostgresException("fk", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation);

        Assert.False(DatabaseExceptions.IsUniqueViolation(exception));
    }

    [Fact]
    public void IsUniqueViolation_WhenNotADatabaseError_ReturnsFalse() =>
        Assert.False(DatabaseExceptions.IsUniqueViolation(new InvalidOperationException()));
}
