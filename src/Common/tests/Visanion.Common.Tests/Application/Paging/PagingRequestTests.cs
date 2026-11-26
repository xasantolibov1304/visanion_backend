namespace Visanion.Common.Tests.Application.Paging;

using Visanion.Common.Application.Paging;

public class PagingRequestTests
{
    [Fact]
    public void Constructor_ClampsFirstAndRows()
    {
        var paging = new PagingRequest<SampleResponse>(-5, 1_000, null, 1);

        Assert.Equal(0, paging.First);
        Assert.Equal(PagingRequest<SampleResponse>.MaxRows, paging.Rows);
    }

    [Fact]
    public void Constructor_WhenRowsIsZero_UsesOneRow()
    {
        var paging = new PagingRequest<SampleResponse>(0, 0, null, 1);

        Assert.Equal(1, paging.Rows);
    }

    [Theory]
    [InlineData("started_on_utc")]
    [InlineData("startedOnUtc")]
    [InlineData("StartedOnUtc")]
    public void Constructor_AcceptsAKnownColumnInAnyCase(string sortField)
    {
        var paging = new PagingRequest<SampleResponse>(0, 10, sortField, -1);

        Assert.Equal("started_on_utc", paging.SortBy);
        Assert.Equal("DESC", paging.SortDirection);
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("id; DROP TABLE users")]
    [InlineData("")]
    public void Constructor_WhenColumnIsUnknown_FallsBackToTheFirstProperty(string sortField)
    {
        var paging = new PagingRequest<SampleResponse>(0, 10, sortField, 1);

        Assert.Equal("id", paging.SortBy);
        Assert.Equal("ASC", paging.SortDirection);
    }

    internal sealed record SampleResponse(Guid Id, DateTime StartedOnUtc);
}
