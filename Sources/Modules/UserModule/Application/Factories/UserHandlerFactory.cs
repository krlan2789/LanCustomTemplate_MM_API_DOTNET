using Microsoft.Extensions.DependencyInjection;

namespace UserModule.Application.Factories;

public class UserHandlerFactory(IServiceProvider _serviceProvider)
{
    public THandler GetHandler<THandler>() where THandler : class
    {
        var scope = _serviceProvider.CreateScope();
        var handler = scope.ServiceProvider.GetService<THandler>() ?? throw new InvalidOperationException($"Handler for type {typeof(THandler).FullName} is not registered.");
        return handler;
    }
}
