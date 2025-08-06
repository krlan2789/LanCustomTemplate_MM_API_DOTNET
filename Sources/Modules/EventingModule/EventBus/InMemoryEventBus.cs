using EventingModule.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Events;

namespace EventingModule.EventBus;

public class InMemoryEventBus(IServiceProvider provider, ILogger<InMemoryEventBus> logger) : IEventBus
{
    private readonly IServiceProvider _provider = provider;
    private readonly ILogger<InMemoryEventBus> _logger = logger;

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct = default) where TEvent : IDomainEvent
    {
        var handlerType = typeof(IEventHandler<>).MakeGenericType(typeof(TEvent));
        var handlers = _provider.GetServices(handlerType);

        var tasks = new List<Task>();
        foreach (var handler in handlers)
        {
            var task = (Task)handlerType.GetMethod("Handle")!.Invoke(handler, [@event, ct])!;
            tasks.Add(task);
        }

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Event handler failed for {Event}", typeof(TEvent).Name);
        }
    }
}
