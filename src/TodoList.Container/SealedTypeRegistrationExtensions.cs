using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace TodoList.Container;

internal static class SealedTypeRegistrationExtensions
{
    public static IServiceCollection AddSealedImplementations(this IServiceCollection services, Assembly assembly, params Type[] markerInterfaces)
    {
        var implementationTypes = assembly.GetTypes()
            .Where(t => t.IsClass && t.IsSealed && !t.IsAbstract);

        foreach (var implementationType in implementationTypes)
        {
            foreach (var serviceInterface in implementationType.GetInterfaces().Where(i => IsMatchingInterface(i, markerInterfaces)))
                services.AddScoped(serviceInterface, implementationType);
        }

        return services;
    }

    private static bool IsMatchingInterface(Type type, Type[] markerInterfaces)
        => !(type.IsGenericType && markerInterfaces.Contains(type.GetGenericTypeDefinition()))
        && type.GetInterfaces().Any(i => i.IsGenericType && markerInterfaces.Contains(i.GetGenericTypeDefinition()));
}
