namespace Visanion.Common.Infrastructure.EventBus;

using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;

internal sealed class IntegrationEventDispatcher(IServiceScopeFactory scopeFactory)
{
    internal async Task<Result> DispatchAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var handlerType = typeof(IIntegrationEventHandler<>).MakeGenericType(integrationEvent.GetType());
        var handlerCount = CountHandlers(handlerType);

        for (var index = 0; index < handlerCount; index++)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var handler = (IIntegrationEventHandler)scope.ServiceProvider.GetServices(handlerType).ElementAt(index)!;

            var result = await handler.HandleAsync(integrationEvent, cancellationToken);
            if (result.IsFailure)
            {
                return result;
            }
        }

        return Result.Success();
    }

    private int CountHandlers(Type handlerType)
    {
        using var scope = scopeFactory.CreateScope();

        return scope.ServiceProvider.GetServices(handlerType).Count();
    }
}
