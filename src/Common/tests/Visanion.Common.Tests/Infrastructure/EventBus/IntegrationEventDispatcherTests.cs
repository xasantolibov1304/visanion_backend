namespace Visanion.Common.Tests.Infrastructure.EventBus;

using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Infrastructure.EventBus;

public class IntegrationEventDispatcherTests
{
    private static readonly SampleIntegrationEvent Event = new(Guid.NewGuid(), DateTime.UnixEpoch, Guid.NewGuid(), "F-1");

    private readonly HandledEvents _handled = new();

    [Fact]
    public async Task DispatchAsync_CallsEveryRegisteredHandler()
    {
        var dispatcher = Dispatcher(new ServiceCollection().AddIntegrationEventHandlers(typeof(FirstSampleHandler).Assembly));

        var result = await dispatcher.DispatchAsync(Event, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal([nameof(FirstSampleHandler), nameof(SecondSampleHandler)], _handled.Calls.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task DispatchAsync_WhenAHandlerFails_ReturnsItsError()
    {
        var services = new ServiceCollection();
        services.AddScoped<Visanion.Common.Application.EventBus.IIntegrationEventHandler<SampleIntegrationEvent>>(
            sp => new SecondSampleHandler(sp.GetRequiredService<HandledEvents>()) { ShouldFail = true });

        var result = await Dispatcher(services).DispatchAsync(Event, CancellationToken.None);

        Assert.Equal(SecondSampleHandler.Failure, result.Error);
    }

    [Fact]
    public async Task DispatchAsync_WhenNoHandlerIsRegistered_Succeeds()
    {
        var result = await Dispatcher(new ServiceCollection()).DispatchAsync(Event, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(_handled.Calls);
    }

    [Fact]
    public void AddIntegrationEventHandlers_RegistersEachHandlerOnce()
    {
        var services = new ServiceCollection()
            .AddIntegrationEventHandlers(typeof(FirstSampleHandler).Assembly)
            .AddIntegrationEventHandlers(typeof(FirstSampleHandler).Assembly);

        Assert.Equal(2, services.Count(descriptor =>
            descriptor.ServiceType == typeof(Visanion.Common.Application.EventBus.IIntegrationEventHandler<SampleIntegrationEvent>)));
    }

    private IntegrationEventDispatcher Dispatcher(IServiceCollection services)
    {
        services.AddSingleton(_handled);

        return new IntegrationEventDispatcher(services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
    }
}
