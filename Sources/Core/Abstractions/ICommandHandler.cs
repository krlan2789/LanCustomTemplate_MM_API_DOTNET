namespace Core.Abstractions;

public interface ICommandHandler<TCommand>
{
    public Task Handle(TCommand command);
}