namespace Visanion.Modules.Billing.UnitTests.AiUsageRecords;

using Microsoft.Extensions.Logging.Abstractions;
using Visanion.Modules.Billing.Application.AiUsageRecords.RecordAiUsage;

public class RecordAiUsageCommandHandlerTests
{
    private readonly FakeAiUsageRecordRepository _records = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    private readonly RecordAiUsageCommand _command = new()
    {
        UsageId = Guid.NewGuid(),
        UserId = Guid.NewGuid(),
        SourceModule = "Interviews",
        SourceId = Guid.NewGuid(),
        Purpose = "InterviewConsul",
        ModelId = "claude-haiku-5-5",
        InputTokens = 1_000,
        OutputTokens = 200,
        CacheReadTokens = 10_000,
        CacheWriteTokens = 0,
        OccurredOnUtc = TestData.Now
    };

    [Fact]
    public async Task Handle_PricesTheUsageWithTheMostSpecificModelPrice()
    {
        var result = await Handler().Handle(_command, default);

        Assert.True(result.IsSuccess);
        var record = Assert.Single(_records.Records);
        Assert.Equal(300, record.CostMicroUsd);
        Assert.Equal(_command.UsageId, record.Id);
    }

    [Fact]
    public async Task Handle_WhenTheModelHasNoPrice_RecordsZeroCost()
    {
        await Handler().Handle(_command with { ModelId = "gemini-flash-latest" }, default);

        Assert.Equal(0, Assert.Single(_records.Records).CostMicroUsd);
    }

    [Fact]
    public async Task Handle_WhenDeliveredTwice_RecordsOnce()
    {
        await Handler().Handle(_command, default);
        await Handler().Handle(_command, default);

        Assert.Single(_records.Records);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    private RecordAiUsageCommandHandler Handler() =>
        new(_unitOfWork, _records, TestData.Options(), NullLogger<RecordAiUsageCommandHandler>.Instance);
}
