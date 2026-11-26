namespace Visanion.Common.Tests.Application.Behaviors;

using Visanion.Common.Application.Behaviors;
using Visanion.Common.Application.Exceptions;
using Visanion.Common.Domain;

public class ExceptionHandlingPipelineBehaviorTests
{
    [Fact]
    public async Task Handle_WhenHandlerThrows_WrapsTheExceptionWithTheRequestName()
    {
        var behavior = new ExceptionHandlingPipelineBehavior<SampleRequest, Result>();
        var failure = new InvalidOperationException("boom");

        var exception = await Assert.ThrowsAsync<VisanionException>(() =>
            behavior.Handle(new SampleRequest(Guid.NewGuid()), _ => throw failure, default));

        Assert.Equal(nameof(SampleRequest), exception.RequestName);
        Assert.Same(failure, exception.InnerException);
    }

    [Fact]
    public async Task Handle_WhenCancelled_LetsTheCancellationThrough()
    {
        var behavior = new ExceptionHandlingPipelineBehavior<SampleRequest, Result>();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            behavior.Handle(new SampleRequest(Guid.NewGuid()), _ => throw new OperationCanceledException(), default));
    }

    internal sealed record SampleRequest(Guid Id);
}
