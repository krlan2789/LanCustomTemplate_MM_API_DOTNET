namespace Core.Abstractions;

public interface IQueryHandler<TQuery, TResult>
{
    public Task<TResult> Handle(TQuery query);
}