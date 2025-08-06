using Shared.Events;

namespace EventingModule.Contracts;

public interface IEventHandler<in TEvent> where TEvent : IDomainEvent
{
    public Task Handle(TEvent @event, CancellationToken ct = default);
}
