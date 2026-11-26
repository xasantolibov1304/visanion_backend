namespace Visanion.Common.Infrastructure.EventBus;

using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Visanion.Common.Application.EventBus;

public static class IntegrationEventHandlerExtensions
{
    public static IServiceCollection AddIntegrationEventHandlers(this IServiceCollection services, Assembly assembly)
    {
        var registrations = assembly.DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .SelectMany(type => type.ImplementedInterfaces
                .Where(IsTypedHandler)
                .Select(handlerInterface => ServiceDescriptor.Scoped(handlerInterface, type)));

        foreach (var registration in registrations)
        {
            services.TryAddEnumerable(registration);
        }

        return services;
    }

    private static bool IsTypedHandler(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>);
}
