namespace Visanion.Common.Infrastructure.Outbox;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

public static class OutboxExtensions
{
    public static IServiceCollection AddOutboxProcessor(this IServiceCollection services, string schema)
    {
        OutboxSql.EnsureValidSchema(schema);

        services.AddSingleton(new OutboxSchema(schema));
        services.TryAddScoped<OutboxProcessor>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, OutboxJobRegistrar>());

        return services;
    }
}
