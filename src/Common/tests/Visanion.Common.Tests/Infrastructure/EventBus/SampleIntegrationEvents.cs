namespace Visanion.Common.Tests.Infrastructure.EventBus;

using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;

public sealed record SampleIntegrationEvent(Guid Id, DateTime OccurredOnUtc, Guid InterviewId, string VisaTypeCode)
    : IntegrationEvent(Id, OccurredOnUtc);

internal sealed class HandledEvents
{
    public List<string> Calls { get; } = [];
}

internal sealed class FirstSampleHandler(HandledEvents handled) : IntegrationEventHandler<SampleIntegrationEvent>
{
    public override Task<Result> HandleAsync(
        SampleIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        handled.Calls.Add(nameof(FirstSampleHandler));
        return Task.FromResult(Result.Success());
    }
}

internal sealed class SecondSampleHandler(HandledEvents handled) : IntegrationEventHandler<SampleIntegrationEvent>
{
    public static readonly Error Failure = Error.Conflict("Sample.Failed", en: "en", uz: "uz", ru: "ru");

    public bool ShouldFail { get; init; }

    public override Task<Result> HandleAsync(
        SampleIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        handled.Calls.Add(nameof(SecondSampleHandler));
        return Task.FromResult(ShouldFail ? Result.Failure(Failure) : Result.Success());
    }
}
