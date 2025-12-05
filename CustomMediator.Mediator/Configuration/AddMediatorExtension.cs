using Microsoft.Extensions.DependencyInjection;

namespace CustomMediator.Mediator.Configuration;

public static class AddMediatorExtension
{
    /// <summary>
    /// Adds mediator dependencies to a service collection
    /// </summary>
    /// <param name="services"></param>
    public static void AddMediator(this IServiceCollection services)
    {
        // Using reflection to automatically add all instances of IRequestHandler to the DI Container
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();

        var handlerTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t.GetInterfaces()
                         .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)));


        foreach (var type in handlerTypes)
        {
            foreach (var iface in type.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)))
            {
                services.AddScoped(iface, type);
            }
        }

        // Adding Mediator Service to the DI Container
        services.AddScoped<IMediator, Mediator>();
    }
}
