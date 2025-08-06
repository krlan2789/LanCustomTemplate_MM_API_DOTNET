using System;
using Microsoft.Extensions.DependencyInjection;

namespace RagModule.Application.Factories;

public class RagHandlerFactory(IServiceProvider _serviceProvider)
{
    public THandler GetHandler<THandler>() where THandler : class
    {
        var scope = _serviceProvider.CreateScope();
        var handler = scope.ServiceProvider.GetService<THandler>() ?? throw new InvalidOperationException($"Handler for type {typeof(THandler).FullName} is not registered.");
        return handler;
    }
}
