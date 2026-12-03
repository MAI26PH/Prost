using System.Diagnostics;
using System.Reflection;

namespace Prost.Api.Common.Options;

internal static partial class OptionsDependencyInjectionExtensions
{
    public static IServiceCollection AddOptionsFromAssembly(
        this IServiceCollection services,
        Assembly assembly)
    {
        var method = typeof(OptionsDependencyInjectionExtensions).GetMethod(
            nameof(AddOptions),
            BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new UnreachableException(
                    $"Missing '{nameof(AddOptions)}' method.");

        foreach (var type in assembly.DefinedTypes)
        {
            if (type is { IsClass: false } or { IsAbstract: true } or { ContainsGenericParameters: true }) continue;

            var attribute = type.GetCustomAttribute<OptionsAttribute>();

            if (attribute is null) continue;

            method.MakeGenericMethod(type).Invoke(null, [services, attribute]);
        }
        return services;
    }
}
