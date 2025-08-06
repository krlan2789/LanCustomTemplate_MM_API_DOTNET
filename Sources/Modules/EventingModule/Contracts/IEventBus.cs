using Shared.Events;

namespace EventingModule.Contracts;

public interface IEventBus
{
    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct = default)
        where TEvent : IDomainEvent;
}
