using EventingModule.Contracts;
using EventingModule.EventBus;
using Microsoft.Extensions.DependencyInjection;

namespace EventingModule;

public static class EventingModule
{
    public static IServiceCollection AddEventingModule(this IServiceCollection services)
    {
        services.AddSingleton<IEventBus, InMemoryEventBus>();

        services.Scan(scan => scan
            .FromApplicationDependencies()
            .AddClasses(classes => classes.AssignableTo(typeof(IEventHandler<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}