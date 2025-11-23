using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CustomMediator.Mediator.Configuration;

public static class AddMediatorExtension
{
    public static void AddMediator(this IServiceCollection services)
    {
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

        services.AddScoped<IMediator, Mediator>();
    }
}
